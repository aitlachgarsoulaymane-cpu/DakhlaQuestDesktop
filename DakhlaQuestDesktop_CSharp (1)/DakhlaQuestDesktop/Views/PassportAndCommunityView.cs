using System.Drawing.Drawing2D;
using DakhlaQuest.Audio;
using DakhlaQuest.Graphics;
using DakhlaQuest.Models;
using DakhlaQuest.Services;

namespace DakhlaQuest.Views;

public sealed class PassportAndCommunityView : ScrollablePagePanel
{
    private readonly DakhlaProgressState _state;
    private readonly HassaniAudioEngine _audio;
    private readonly Action _onProgressChanged;
    private readonly Action<string> _notify;

    private string _section = "passport"; // passport | badges | leaderboard
    private string _sortBy = "xp";
    private string _postcardScene = "coucher-dune";
    private int _greetingIdx;
    private string _customNote = "Entre lagune turquoise et traditions hassanies à Dakhla.";
    private readonly System.Windows.Forms.Timer _animTimer;
    private float _animPhase;
    private readonly List<Control> _animPanels = new();

    private static readonly (string Id, string Label)[] PostcardScenes =
    {
        ("coucher-dune", "Coucher sur la Dune Blanche"),
        ("lagune-azur", "Grand Lagon Turquoise"),
        ("nuit-khaima", "Soirée Étoilée Khaïma")
    };

    private static readonly (string Fr, string Ar)[] Greetings =
    {
        ("Marhaba bikoum f Dakhla", "مرحبا بكم في الداخلة"),
        ("Bismillah — Bienvenue sous la Khaïma", "بسم الله — خيمة الكرم"),
        ("Ya salam 3la l’bhar w l’lagune", "يا سلام على البحيرة"),
        ("Tbarkallah — Souvenir du Sahara Atlantique", "تبارك الله")
    };

    public PassportAndCommunityView(
        DakhlaProgressState state,
        HassaniAudioEngine audio,
        Action onProgressChanged,
        Action<string> notify,
        string initialSection = "passport")
    {
        _state = state;
        _audio = audio;
        _onProgressChanged = onProgressChanged;
        _notify = notify;
        _section = initialSection;

        _animTimer = new System.Windows.Forms.Timer { Interval = 45 };
        _animTimer.Tick += (_, _) =>
        {
            _animPhase += 0.05f;
            foreach (var c in _animPanels)
            {
                if (!c.IsDisposed) c.Invalidate();
            }
        };
        VisibleChanged += (_, _) => _animTimer.Enabled = Visible && _animPanels.Count > 0;

        Rebuild();
        _animTimer.Start();
    }

    public void ShowSection(string section)
    {
        if (_section == section) return;
        _section = section;
        Rebuild();
    }

    public void Rebuild()
    {
        ClearSections();
        _animPanels.Clear();

        var nav = UiFactory.MakeFlowRow(10);
        foreach (var (id, lbl) in new[]
                 {
                     ("passport", DakhlaI18n.T("pass.tab_pass")),
                     ("badges", DakhlaI18n.T("pass.tab_badges")),
                     ("leaderboard", DakhlaI18n.T("pass.tab_board"))
                 })
        {
            bool act = _section == id;
            var btn = UiFactory.MakeButton(lbl, act ? SahrawiPalette.Indigo : Color.White,
                act ? Color.White : SahrawiPalette.Indigo, 0, 36);
            string idCopy = id;
            btn.Click += (_, _) => { _section = idCopy; Rebuild(); };
            nav.Controls.Add(btn);
        }
        AddSection(nav, 10);

        if (_section == "badges") BuildBadges();
        else if (_section == "leaderboard") BuildLeaderboard();
        else BuildPassportAndPostcard();

        _animTimer.Enabled = Visible && _animPanels.Count > 0;
        FinishLayout(resetScroll: true);
    }

    private void BuildBadges()
    {
        var stats = DakhlaStateEngine.ComputeStats(_state);
        var hdr = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 20, 14)
        {
            AccentStripe = SahrawiPalette.Gold
        };
        hdr.AddRow(UiFactory.MakeText(DakhlaI18n.T("pass.badges_hdr", stats.UnlockedBadgeCodes.Count, stats.TotalBadgesCount),
            14f, FontStyle.Bold, SahrawiPalette.Indigo), 2);
        hdr.AddRow(UiFactory.MakeText(DakhlaI18n.T("pass.badges_sub"),
            9.2f, FontStyle.Regular, SahrawiPalette.SlateText), 0);
        AddSection(hdr, 14);

        var grid = UiFactory.MakeGrid(33.33f, 33.33f, 33.33f);
        for (int i = 0; i < DakhlaContentCatalog.Badges.Count; i++)
        {
            var b = DakhlaContentCatalog.Badges[i];
            bool unlocked = stats.UnlockedBadgeCodes.Contains(b.Code);
            int col = i % 3;
            int row = i / 3;

            Color cardBg = unlocked ? Color.White : SahrawiPalette.SandBg;
            Color cardBorder = unlocked ? (b.Tier == "Or" ? SahrawiPalette.Gold : SahrawiPalette.Emerald) : SahrawiPalette.BorderSand;
            var card = UiFactory.MakeGridCard(cardBg, cardBorder, 14);
            if (unlocked)
                card.AccentStripe = b.Tier == "Or" ? SahrawiPalette.Gold : b.Tier == "Argent" ? SahrawiPalette.Lagoon : SahrawiPalette.Emerald;

            var innerGrid = UiFactory.MakeGrid(30f, 70f);

            var medalBox = new DoubleBufferedPanel
            {
                Size = new Size(86, 94),
                MinimumSize = new Size(86, 94),
                BackColor = cardBg
            };
            var bCopy = b;
            bool unlCopy = unlocked;
            medalBox.Paint += (_, e) => SahrawiArtRenderer.DrawBadgeMedallion(
                e.Graphics, new RectangleF(0, 0, medalBox.Width, medalBox.Height), bCopy, unlCopy, _animPhase);
            if (unlocked) _animPanels.Add(medalBox);

            var infoCol = new BorderedCard(cardBg, cardBg, 0, 0) { Margin = new Padding(0) };
            infoCol.AddRow(UiFactory.MakeMonoText($"{b.Code} · {DakhlaI18n.BadgeCategory(b)} ({DakhlaI18n.BadgeTier(b)})", 8.2f, FontStyle.Bold,
                unlocked ? SahrawiPalette.Amber : SahrawiPalette.SlateText), 3);
            infoCol.AddRow(UiFactory.MakeText((unlocked ? "✓ " : "○ ") + DakhlaI18n.BadgeTitle(b), 10.8f, FontStyle.Bold,
                unlocked ? SahrawiPalette.Indigo : SahrawiPalette.SlateText), 4);
            infoCol.AddRow(UiFactory.MakeText(DakhlaI18n.BadgeDesc(b), 8.6f, FontStyle.Regular, SahrawiPalette.SlateText), 6);
            string rule = DakhlaI18n.BadgeRule(b);
            string cond = b.BonusXp > 0 ? $"{rule} (+{b.BonusXp} XP)" : rule;
            infoCol.AddRow(UiFactory.MakeText(DakhlaI18n.T("pass.cond_prefix", cond), 8.2f, FontStyle.Italic,
                unlocked ? SahrawiPalette.Emerald : SahrawiPalette.Lagoon), 0);

            UiFactory.AddGridCell(innerGrid, medalBox, 0, 0, 10);
            UiFactory.AddGridCell(innerGrid, infoCol, 1, 0, 0);
            card.AddRow(innerGrid, 0);

            UiFactory.AddGridCell(grid, card, col, row, 12, 12);
        }
        AddSection(grid, 0);
    }

    private void BuildLeaderboard()
    {
        var board = DakhlaStateEngine.BuildRankedLeaderboard(_state, _sortBy);

        var hdr = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 20, 14);
        var hdrGrid = UiFactory.MakeGrid(50f, 50f);
        UiFactory.AddGridCell(hdrGrid, UiFactory.MakeText(DakhlaI18n.T("pass.board_hdr"),
            13.5f, FontStyle.Bold, SahrawiPalette.Indigo), 0, 0, 12);

        var actionsFlow = UiFactory.MakeFlowRow(0);
        actionsFlow.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        foreach (var (sId, lbl) in new[] { ("xp", DakhlaI18n.T("pass.sort_xp")), ("accuracy", DakhlaI18n.T("pass.sort_acc")), ("badges", DakhlaI18n.T("pass.sort_bdg")) })
        {
            bool act = _sortBy == sId;
            var b = UiFactory.MakeButton(lbl, act ? SahrawiPalette.Indigo : SahrawiPalette.SandSoft,
                act ? Color.White : SahrawiPalette.Indigo, 0, 32);
            string c = sId;
            b.Click += (_, _) => { _sortBy = c; Rebuild(); };
            actionsFlow.Controls.Add(b);
        }

        var saveScoreBtn = UiFactory.MakeButton(DakhlaI18n.T("pass.fix_score"), SahrawiPalette.Amber, Color.White, 0, 32);
        saveScoreBtn.Margin = new Padding(4, 0, 0, 6);
        saveScoreBtn.Enabled = _state.Profile != null;
        saveScoreBtn.Click += (_, _) =>
        {
            DakhlaStateEngine.SaveMyScoreToLeaderboard(_state);
            _audio.PlayGentleChime();
            _notify(DakhlaI18n.T("pass.score_saved"));
            Rebuild();
        };
        actionsFlow.Controls.Add(saveScoreBtn);

        UiFactory.AddGridCell(hdrGrid, actionsFlow, 1, 0, 0);
        hdr.AddRow(hdrGrid, 0);
        AddSection(hdr, 14);

        var tableCard = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 18, 16);

        var thGrid = UiFactory.MakeGrid(8f, 25f, 15f, 22f, 10f, 10f, 10f);
        thGrid.Margin = new Padding(10, 0, 10, 8);
        UiFactory.AddGridCell(thGrid, UiFactory.MakeMonoText(DakhlaI18n.T("pass.col_rank"), 8.8f, FontStyle.Bold, SahrawiPalette.SlateText), 0, 0, 6);
        UiFactory.AddGridCell(thGrid, UiFactory.MakeMonoText(DakhlaI18n.T("pass.col_exp"), 8.8f, FontStyle.Bold, SahrawiPalette.SlateText), 1, 0, 6);
        UiFactory.AddGridCell(thGrid, UiFactory.MakeMonoText(DakhlaI18n.T("pass.col_city"), 8.8f, FontStyle.Bold, SahrawiPalette.SlateText), 2, 0, 6);
        UiFactory.AddGridCell(thGrid, UiFactory.MakeMonoText(DakhlaI18n.T("pass.col_theme"), 8.8f, FontStyle.Bold, SahrawiPalette.SlateText), 3, 0, 6);
        UiFactory.AddGridCell(thGrid, UiFactory.MakeMonoText(DakhlaI18n.T("pass.col_bdg"), 8.8f, FontStyle.Bold, SahrawiPalette.SlateText), 4, 0, 6);
        UiFactory.AddGridCell(thGrid, UiFactory.MakeMonoText(DakhlaI18n.T("pass.col_rate"), 8.8f, FontStyle.Bold, SahrawiPalette.SlateText), 5, 0, 6);
        var xpHdr = UiFactory.MakeMonoText("XP", 8.8f, FontStyle.Bold, SahrawiPalette.SlateText);
        xpHdr.Anchor = AnchorStyles.Right;
        UiFactory.AddGridCell(thGrid, xpHdr, 6, 0, 0);
        tableCard.AddRow(thGrid, 6);

        for (int i = 0; i < board.Count; i++)
        {
            var e = board[i];
            Color rowBg = e.IsCurrentUser ? Color.FromArgb(240, 249, 255) : SahrawiPalette.SandBg;
            Color rowBorder = e.IsCurrentUser ? SahrawiPalette.Lagoon : SahrawiPalette.BorderSand;
            var rowCard = new BorderedCard(rowBg, rowBorder, 12, 8);
            var rGrid = UiFactory.MakeGrid(8f, 6f, 22f, 14f, 22f, 9f, 9f, 10f);

            string name = e.IsCurrentUser ? $"{e.Pseudonyme} {DakhlaI18n.T("pass.you")}" : e.Pseudonyme;
            Color rankCol = i == 0 ? SahrawiPalette.Amber : i == 1 ? SahrawiPalette.Lagoon : SahrawiPalette.Indigo;
            UiFactory.AddGridCell(rGrid, UiFactory.MakeMonoText($"#{i + 1}", 9.5f, FontStyle.Bold, rankCol), 0, 0, 4);

            var avPanel = new DoubleBufferedPanel { Size = new Size(32, 32), MinimumSize = new Size(32, 32), BackColor = rowBg };
            var avCfg = e.Avatar ?? (e.IsCurrentUser ? _state.Profile?.Avatar : new SahrawiAvatarConfig
            {
                FabricColor = (i % 4) switch { 0 => "indigo", 1 => "turquoise", 2 => "sable", _ => "bordeaux" },
                Headwear = i % 2 == 0 ? "cheche" : "couronne"
            });
            avPanel.Paint += (_, pe) => SahrawiArtRenderer.DrawSahrawiAvatar(pe.Graphics, 16, 16, 15, avCfg);
            UiFactory.AddGridCell(rGrid, avPanel, 1, 0, 6);

            UiFactory.AddGridCell(rGrid, UiFactory.MakeText(name, 9.5f, FontStyle.Bold, e.IsCurrentUser ? SahrawiPalette.Lagoon : SahrawiPalette.Indigo), 2, 0, 6);
            UiFactory.AddGridCell(rGrid, UiFactory.MakeText(e.OriginCity, 9f, FontStyle.Regular, SahrawiPalette.SlateText), 3, 0, 6);
            UiFactory.AddGridCell(rGrid, UiFactory.MakeText(e.PreferredThemeLabel, 8.8f, FontStyle.Regular, SahrawiPalette.SlateText), 4, 0, 6);
            UiFactory.AddGridCell(rGrid, UiFactory.MakeMonoText($"{e.BadgesCount}/12", 9f, FontStyle.Bold, SahrawiPalette.Indigo), 5, 0, 6);
            UiFactory.AddGridCell(rGrid, UiFactory.MakeMonoText($"{e.SuccessRatePct} %", 9f, FontStyle.Bold, SahrawiPalette.Emerald), 6, 0, 6);
            var xpLbl = UiFactory.MakeMonoText($"{e.TotalXp} XP", 9.8f, FontStyle.Bold, SahrawiPalette.Amber);
            xpLbl.Anchor = AnchorStyles.Right;
            UiFactory.AddGridCell(rGrid, xpLbl, 7, 0, 0);

            rowCard.AddRow(rGrid, 0);
            tableCard.AddRow(rowCard, i == board.Count - 1 ? 0 : 8);
        }

        AddSection(tableCard, 0);
    }

    private void BuildPassportAndPostcard()
    {
        var stats = DakhlaStateEngine.ComputeStats(_state);

        // 1. Sceau Passeport illustré & Sauvegarde JSON
        var passCard = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.IndigoDeep, 22, 16);
        passCard.AddRow(new SahrawiMotifStrip(darkTone: true), 10);

        var passGrid = UiFactory.MakeGrid(12f, 52f, 36f);

        var crestBox = new DoubleBufferedPanel { Size = new Size(84, 84), MinimumSize = new Size(84, 84), BackColor = SahrawiPalette.Indigo };
        crestBox.Paint += (_, e) => SahrawiArtRenderer.DrawPassportCrest(
            e.Graphics, new RectangleF(0, 0, crestBox.Width, crestBox.Height), stats.MasterBadgeUnlocked, _animPhase);
        _animPanels.Add(crestBox);

        var passLeft = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.Indigo, 0, 0) { Margin = new Padding(0) };
        passLeft.AddRow(UiFactory.MakeText(DakhlaI18n.T("pass.official_eye"), 9f, FontStyle.Bold, SahrawiPalette.GoldSoft), 4);
        passLeft.AddRow(UiFactory.MakeText(
            stats.MasterBadgeUnlocked
                ? DakhlaI18n.T("pass.unlocked_title")
                : DakhlaI18n.T("pass.locked_title", stats.CompletedCount, stats.TotalStages),
            14f, FontStyle.Bold, Color.White), 6);
        passLeft.AddRow(UiFactory.MakeMonoText(
            DakhlaI18n.T("pass.stats_line", stats.TotalXp, stats.UnlockedBadgeCodes.Count, stats.TotalBadgesCount, _state.PurchasedSoukIds.Count),
            9.5f, FontStyle.Bold, Color.Cyan), 0);

        var passBtns = UiFactory.MakeFlowRow(0);
        passBtns.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        var btnSaveJson = UiFactory.MakeButton(DakhlaI18n.T("pass.btn_save_json"), SahrawiPalette.Gold, SahrawiPalette.Indigo, 0, 36);
        btnSaveJson.Click += (_, _) => ExportJson();
        passBtns.Controls.Add(btnSaveJson);

        var btnLoadJson = UiFactory.MakeButton(DakhlaI18n.T("pass.btn_load_json"), SahrawiPalette.IndigoMid, Color.White, 0, 36);
        btnLoadJson.Margin = new Padding(0, 0, 0, 6);
        btnLoadJson.Click += (_, _) => ImportJson();
        passBtns.Controls.Add(btnLoadJson);

        UiFactory.AddGridCell(passGrid, crestBox, 0, 0, 14);
        UiFactory.AddGridCell(passGrid, passLeft, 1, 0, 14);
        UiFactory.AddGridCell(passGrid, passBtns, 2, 0, 0);
        passCard.AddRow(passGrid, 0);
        AddSection(passCard, 14);

        // 2. Personnalisation Carte Postale PNG + Aperçu responsive 1120:690
        var previewBox = new DoubleBufferedPanel
        {
            Height = 560,
            MinimumSize = new Size(0, 420),
            BackColor = SahrawiPalette.SandBg
        };
        previewBox.Paint += (_, e) =>
        {
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            using var bmp = RenderCurrentPostcard();
            float ratio = 1120f / 690f;
            float w = previewBox.Width;
            float h = w / ratio;
            if (h > previewBox.Height)
            {
                h = previewBox.Height;
                w = h * ratio;
            }
            float ox = (previewBox.Width - w) / 2f;
            float oy = (previewBox.Height - h) / 2f;
            e.Graphics.DrawImage(bmp, ox, oy, w, h);
        };

        var customCard = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 20, 16);
        customCard.AddRow(UiFactory.MakeText(DakhlaI18n.T("pass.pc_hdr"),
            12f, FontStyle.Bold, SahrawiPalette.Indigo), 10);

        var sceneFlow = UiFactory.MakeFlowRow(10);
        foreach (var (scId, scLbl) in PostcardScenes)
        {
            bool act = _postcardScene == scId;
            var sb = UiFactory.MakeButton(scLbl, act ? SahrawiPalette.Indigo : SahrawiPalette.SandSoft,
                act ? Color.White : SahrawiPalette.Indigo, 0, 32);
            sb.Font = UiFactory.GetFont("Segoe UI", 8.8f, FontStyle.Bold);
            string copy = scId;
            sb.Click += (_, _) => { _postcardScene = copy; Rebuild(); };
            sceneFlow.Controls.Add(sb);
        }
        customCard.AddRow(sceneFlow, 10);

        var inputGrid = UiFactory.MakeGrid(28f, 12f, 36f, 24f);
        var cbGreet = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = UiFactory.GetFont("Segoe UI", 9.5f),
            Anchor = AnchorStyles.Left | AnchorStyles.Right
        };
        foreach (var g in Greetings) cbGreet.Items.Add(g.Fr);
        cbGreet.SelectedIndex = _greetingIdx;
        cbGreet.SelectedIndexChanged += (_, _) =>
        {
            _greetingIdx = cbGreet.SelectedIndex;
            previewBox.Invalidate();
        };

        var btnSpeakGreet = UiFactory.MakeButton(DakhlaI18n.T("pass.pc_voice_btn"), SahrawiPalette.Indigo, Color.White, 0, 32);
        btnSpeakGreet.Margin = new Padding(0);
        btnSpeakGreet.Click += (_, _) =>
        {
            var gr = Greetings[Math.Clamp(_greetingIdx, 0, Greetings.Length - 1)];
            _audio.SpeakHassaniCue($"{gr.Fr} · {gr.Ar}", null, _state.Language);
        };

        var txtNote = new TextBox
        {
            MaxLength = 65,
            Text = _customNote,
            Font = UiFactory.GetFont("Segoe UI", 9.5f),
            Anchor = AnchorStyles.Left | AnchorStyles.Right
        };
        txtNote.TextChanged += (_, _) =>
        {
            _customNote = txtNote.Text;
            previewBox.Invalidate();
        };

        var btnExportPng = UiFactory.MakeFullWidthButton(DakhlaI18n.T("pass.pc_export_png"), SahrawiPalette.Amber, Color.White, 36);
        btnExportPng.Margin = new Padding(0);
        btnExportPng.Click += (_, _) =>
        {
            using var sfd = new SaveFileDialog
            {
                Title = "Enregistrer votre Carte Postale Souvenir de Dakhla",
                Filter = "Image PNG (*.png)|*.png",
                FileName = $"carte-postale-dakhla-{(_state.Profile?.Pseudonyme ?? "visiteur").ToLowerInvariant()}.png"
            };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using var bmp = RenderCurrentPostcard();
                bmp.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);
                _audio.PlayVictoryFanfare();
                _notify(DakhlaI18n.T("pass.png_saved"));
            }
        };

        UiFactory.AddGridCell(inputGrid, cbGreet, 0, 0, 8);
        UiFactory.AddGridCell(inputGrid, btnSpeakGreet, 1, 0, 10);
        UiFactory.AddGridCell(inputGrid, txtNote, 2, 0, 12);
        UiFactory.AddGridCell(inputGrid, btnExportPng, 3, 0, 0);
        customCard.AddRow(inputGrid, 0);

        AddSection(customCard, 12);

        var previewCard = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 14, 14);
        previewCard.AddRow(previewBox, 0);
        AddSection(previewCard, 0);
    }

    private Bitmap RenderCurrentPostcard()
    {
        var stats = DakhlaStateEngine.ComputeStats(_state);
        var gr = Greetings[Math.Clamp(_greetingIdx, 0, Greetings.Length - 1)];
        return SahrawiArtRenderer.RenderPostcardBitmap(
            _state.Profile, stats, _state.PurchasedSoukIds, _postcardScene, gr.Fr, gr.Ar, _customNote);
    }

    private void ExportJson()
    {
        using var sfd = new SaveFileDialog
        {
            Title = "Sauvegarder votre progression DakhlaQuest",
            Filter = "Fichier JSON (*.json)|*.json",
            FileName = "DakhlaQuest_Progression.json"
        };
        if (sfd.ShowDialog() == DialogResult.OK)
        {
            DakhlaStateEngine.SaveProgress(_state, sfd.FileName);
            _audio.PlayGentleChime();
            _notify(DakhlaI18n.T("pass.json_saved"));
        }
    }

    private void ImportJson()
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Charger une progression DakhlaQuest",
            Filter = "Fichier JSON (*.json)|*.json"
        };
        if (ofd.ShowDialog() == DialogResult.OK)
        {
            try
            {
                var loaded = DakhlaStateEngine.LoadProgress(ofd.FileName);
                _state.Profile = loaded.Profile;
                _state.StageResults = loaded.StageResults;
                _state.UnlockedBadges = loaded.UnlockedBadges;
                _state.ActiveStageId = loaded.ActiveStageId;
                _state.GameReward = loaded.GameReward;
                _state.LearnedWordIds = loaded.LearnedWordIds;
                _state.InstrumentMastered = loaded.InstrumentMastered;
                _state.ChronoBestScore = loaded.ChronoBestScore;
                _state.ChronoBestStreak = loaded.ChronoBestStreak;
                _state.ChronoCompleted = loaded.ChronoCompleted;
                _state.PurchasedSoukIds = loaded.PurchasedSoukIds;
                _state.PlaceCheckIns = loaded.PlaceCheckIns ?? new();
                _state.LocalLeaderboard = loaded.LocalLeaderboard;
                _state.Language = loaded.Language;
                DakhlaI18n.Current = loaded.Language;
                _audio.PlayVictoryFanfare();
                _notify(DakhlaI18n.T("pass.json_loaded"));
                _onProgressChanged();
                Rebuild();
            }
            catch (Exception ex)
            {
                _notify("Erreur JSON : " + ex.Message);
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _animTimer.Stop();
            _animTimer.Dispose();
        }
        base.Dispose(disposing);
    }
}
