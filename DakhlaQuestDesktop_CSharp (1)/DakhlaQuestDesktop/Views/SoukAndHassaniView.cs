using System.Drawing.Drawing2D;
using DakhlaQuest.Audio;
using DakhlaQuest.Graphics;
using DakhlaQuest.Models;
using DakhlaQuest.Services;

namespace DakhlaQuest.Views;

public sealed class SoukAndHassaniView : ScrollablePagePanel
{
    private readonly DakhlaProgressState _state;
    private readonly HassaniAudioEngine _audio;
    private readonly Action _onProgressChanged;
    private readonly Action<string> _openStage;
    private readonly Action _openGames;
    private readonly Action<string> _notify;

    private string _category = "Tous";
    private bool _onlyAffordable;
    private string _searchQuery = string.Empty;
    private Panel? _soukGridHost;

    public SoukAndHassaniView(
        DakhlaProgressState state,
        HassaniAudioEngine audio,
        Action onProgressChanged,
        Action<string> openStage,
        Action openGames,
        Action<string> notify)
    {
        _state = state;
        _audio = audio;
        _onProgressChanged = onProgressChanged;
        _openStage = openStage;
        _openGames = openGames;
        _notify = notify;
        Rebuild();
    }

    public void Rebuild()
    {
        ClearSections();

        var stats = DakhlaStateEngine.ComputeStats(_state);
        var purchased = _state.PurchasedSoukIds.ToHashSet();

        // 1. Editorial Split Hero (Photo artisanat + Pièce recommandée + KPIs)
        var hero = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.IndigoDeep, 22, 18);
        hero.AddRow(new SahrawiMotifStrip(darkTone: true), 12);

        var heroGrid = UiFactory.MakeGrid(56f, 44f);

        var heroLeft = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.Indigo, 0, 0) { Margin = new Padding(0) };
        heroLeft.AddRow(UiFactory.MakeText(DakhlaI18n.T("souk.hero_badge"), 8.5f, FontStyle.Bold, SahrawiPalette.Gold), 4);
        heroLeft.AddRow(UiFactory.MakeText(DakhlaI18n.T("souk.eye"), 9f, FontStyle.Bold, SahrawiPalette.GoldSoft), 4);
        heroLeft.AddRow(UiFactory.MakeText(DakhlaI18n.T("souk.title"), 15.5f, FontStyle.Bold, Color.White), 6);
        heroLeft.AddRow(UiFactory.MakeText(DakhlaI18n.T("souk.sub"), 9.2f, FontStyle.Regular, Color.FromArgb(203, 213, 225)), 12);

        var kpiBox = UiFactory.MakeGridCard(SahrawiPalette.IndigoMid, SahrawiPalette.Lagoon, 12);
        var kpiGrid = UiFactory.MakeGrid(33.33f, 33.33f, 33.33f);

        var k1 = new BorderedCard(SahrawiPalette.IndigoMid, SahrawiPalette.IndigoMid, 4, 2) { Margin = new Padding(0) };
        k1.AddRow(UiFactory.MakeText(DakhlaI18n.T("souk.bal"), 8.5f, FontStyle.Regular, Color.LightGray), 2);
        k1.AddRow(UiFactory.MakeMonoText($"{stats.AvailableSoukXp} XP", 12.5f, FontStyle.Bold, SahrawiPalette.GoldSoft), 0);

        var k2 = new BorderedCard(SahrawiPalette.IndigoMid, SahrawiPalette.IndigoMid, 4, 2) { Margin = new Padding(0) };
        k2.AddRow(UiFactory.MakeText(DakhlaI18n.T("souk.col"), 8.5f, FontStyle.Regular, Color.LightGray), 2);
        k2.AddRow(UiFactory.MakeMonoText($"{purchased.Count}/{DakhlaContentCatalog.SoukItems.Count}", 12.5f, FontStyle.Bold, Color.White), 0);

        var k3 = new BorderedCard(SahrawiPalette.IndigoMid, SahrawiPalette.IndigoMid, 4, 2) { Margin = new Padding(0) };
        k3.AddRow(UiFactory.MakeText(DakhlaI18n.T("souk.tot"), 8.5f, FontStyle.Regular, Color.LightGray), 2);
        k3.AddRow(UiFactory.MakeMonoText($"{stats.TotalXp} XP", 12.5f, FontStyle.Bold, Color.Cyan), 0);

        UiFactory.AddGridCell(kpiGrid, k1, 0, 0, 8);
        UiFactory.AddGridCell(kpiGrid, k2, 1, 0, 8);
        UiFactory.AddGridCell(kpiGrid, k3, 2, 0, 0);
        kpiBox.AddRow(kpiGrid, 0);
        heroLeft.AddRow(kpiBox, 0);

        // Colonne droite : Visuel photo + Spotlight pièce recommandée
        var spotlight = DakhlaContentCatalog.SoukItems.FirstOrDefault(x => !purchased.Contains(x.Id) && stats.AvailableSoukXp >= x.CostXp)
                        ?? DakhlaContentCatalog.SoukItems.FirstOrDefault(x => !purchased.Contains(x.Id))
                        ?? DakhlaContentCatalog.SoukItems[0];

        var heroRight = UiFactory.MakeGridCard(SahrawiPalette.IndigoDeep, SahrawiPalette.Lagoon, 12);
        var heroPhoto = new DoubleBufferedPanel
        {
            Height = 138,
            MinimumSize = new Size(0, 138),
            BackColor = SahrawiPalette.IndigoDeep,
            Cursor = Cursors.Hand
        };
        heroPhoto.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new RectangleF(0, 0, heroPhoto.Width, heroPhoto.Height);
            using var clip = SahrawiArtRenderer.CreateRoundedRect(rect, 10f);
            var prev = g.Clip;
            g.SetClip(clip);
            if (!SahrawiArtRenderer.DrawPhotoCover(g, rect, "tea_artisanat", zoom: 1.05f, highQuality: true))
            {
                SahrawiArtRenderer.DrawSoukCraftPhoto(g, rect, spotlight.VisualType, 10f);
            }
            using var scrim = new LinearGradientBrush(
                new PointF(0, heroPhoto.Height * 0.42f), new PointF(0, heroPhoto.Height),
                Color.FromArgb(0, 11, 28, 54), Color.FromArgb(210, 11, 28, 54));
            g.FillRectangle(scrim, 0, heroPhoto.Height * 0.42f, heroPhoto.Width, heroPhoto.Height * 0.58f);
            g.Clip = prev;
        };
        bool spotOwned = purchased.Contains(spotlight.Id);
        heroPhoto.Click += (_, _) => ShowInspectDialog(spotlight, spotOwned, stats.AvailableSoukXp);
        heroRight.AddRow(heroPhoto, 8);

        var spotRow = UiFactory.MakeGrid(68f, 32f);
        var spotInfo = new BorderedCard(SahrawiPalette.IndigoDeep, SahrawiPalette.IndigoDeep, 0, 0) { Margin = new Padding(0) };
        spotInfo.AddRow(UiFactory.MakeMonoText(DakhlaI18n.T("souk.spotlight_kicker"), 8.2f, FontStyle.Bold, SahrawiPalette.Gold), 2);
        spotInfo.AddRow(UiFactory.MakeText(DakhlaI18n.SoukItemTitle(spotlight), 10.5f, FontStyle.Bold, Color.White), 2);
        spotInfo.AddRow(UiFactory.MakeText($"{DakhlaI18n.SoukItemOrigin(spotlight)} · {spotlight.CostXp} XP", 8.2f, FontStyle.Regular, SahrawiPalette.GoldSoft), 0);

        var spotBtn = UiFactory.MakeButton(DakhlaI18n.T("souk.inspect"), SahrawiPalette.Gold, SahrawiPalette.IndigoDeep, 0, 32);
        spotBtn.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        spotBtn.Click += (_, _) => ShowInspectDialog(spotlight, spotOwned, stats.AvailableSoukXp);

        UiFactory.AddGridCell(spotRow, spotInfo, 0, 0, 8);
        UiFactory.AddGridCell(spotRow, spotBtn, 1, 0, 0);
        heroRight.AddRow(spotRow, 0);

        UiFactory.AddGridCell(heroGrid, heroLeft, 0, 0, 18);
        UiFactory.AddGridCell(heroGrid, heroRight, 1, 0, 0);
        hero.AddRow(heroGrid, 0);
        AddSection(hero, 14);

        // 2. Filtres catégories + Accessible + Recherche + Espace Jeux
        int affordCount = DakhlaContentCatalog.SoukItems.Count(x => !purchased.Contains(x.Id) && stats.AvailableSoukXp >= x.CostXp);
        var filterCard = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 16, 12);
        var filterBar = UiFactory.MakeGrid(46f, 28f, 26f);

        var catFlow = UiFactory.MakeFlowRow(0);
        foreach (var cat in new[] { "Tous", "Hospitalité", "Artisanat", "Nautique" })
        {
            bool act = _category == cat && !_onlyAffordable;
            var fb = UiFactory.MakeButton(DakhlaI18n.SoukCategoryLabel(cat), act ? SahrawiPalette.Indigo : SahrawiPalette.SandBg,
                act ? Color.White : SahrawiPalette.Indigo, 0, 34);
            string cCopy = cat;
            fb.Click += (_, _) => { _category = cCopy; _onlyAffordable = false; Rebuild(); };
            catFlow.Controls.Add(fb);
        }
        var btnAfford = UiFactory.MakeButton(DakhlaI18n.T("souk.filter_affordable", affordCount),
            _onlyAffordable ? SahrawiPalette.Emerald : SahrawiPalette.SandSoft,
            _onlyAffordable ? Color.White : SahrawiPalette.Indigo, 0, 34);
        btnAfford.Click += (_, _) => { _onlyAffordable = !_onlyAffordable; Rebuild(); };
        catFlow.Controls.Add(btnAfford);

        var txtSearch = new TextBox
        {
            Text = _searchQuery,
            PlaceholderText = DakhlaI18n.T("souk.search_placeholder"),
            Font = UiFactory.GetFont("Segoe UI", 9.5f),
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 4, 0, 4)
        };
        txtSearch.TextChanged += (_, _) =>
        {
            _searchQuery = txtSearch.Text;
            PopulateSoukGrid();
        };

        var rightFlow = UiFactory.MakeFlowRow(0);
        rightFlow.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        var btnMoreXp = UiFactory.MakeButton(DakhlaI18n.T("souk.more_xp"), SahrawiPalette.Lagoon, Color.White, 0, 34);
        btnMoreXp.Margin = new Padding(0, 0, 0, 4);
        btnMoreXp.Click += (_, _) => _openGames();
        rightFlow.Controls.Add(btnMoreXp);

        UiFactory.AddGridCell(filterBar, catFlow, 0, 0, 10);
        UiFactory.AddGridCell(filterBar, txtSearch, 1, 0, 10);
        UiFactory.AddGridCell(filterBar, rightFlow, 2, 0, 0);
        filterCard.AddRow(filterBar, 0);
        AddSection(filterCard, 12);

        // 3. Conteneur dynamique de la grille des objets du Souk
        _soukGridHost = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 0,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = SahrawiPalette.SandBg,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        _soukGridHost.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        AddSection(_soukGridHost, 16);
        PopulateSoukGrid();

        // 4. Salon Hassani Sombre Indigo · Vocabulaire Vocal + Barre de Maîtrise
        var hassaniBox = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.IndigoDeep, 22, 18);
        hassaniBox.AddRow(new SahrawiMotifStrip(darkTone: true), 10);

        var learned = _state.LearnedWordIds.ToHashSet();
        int totalWords = DakhlaContentCatalog.HassaniWords.Count;

        var hasHead = UiFactory.MakeGrid(70f, 30f);
        var headLeft = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.Indigo, 0, 0) { Margin = new Padding(0) };
        headLeft.AddRow(UiFactory.MakeText(DakhlaI18n.T("souk.voc_hdr"), 12.5f, FontStyle.Bold, Color.White), 4);
        headLeft.AddRow(UiFactory.MakeText(DakhlaI18n.T("souk.voc_sub"), 9f, FontStyle.Regular, Color.FromArgb(203, 213, 225)), 0);

        var countLbl = UiFactory.MakeMonoText(DakhlaI18n.T("souk.voc_count", learned.Count, totalWords),
            10f, FontStyle.Bold, SahrawiPalette.GoldSoft);
        countLbl.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        UiFactory.AddGridCell(hasHead, headLeft, 0, 0, 12);
        UiFactory.AddGridCell(hasHead, countLbl, 1, 0, 0);
        hassaniBox.AddRow(hasHead, 10);

        var masteryBar = new DoubleBufferedPanel
        {
            Height = 10,
            MinimumSize = new Size(0, 10),
            BackColor = SahrawiPalette.Indigo
        };
        masteryBar.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var track = new RectangleF(0, 1, Math.Max(40, masteryBar.Width - 2), 8);
            using var tPath = SahrawiArtRenderer.CreateRoundedRect(track, 4f);
            using var tBr = new SolidBrush(SahrawiPalette.IndigoDeep);
            g.FillPath(tBr, tPath);

            float frac = totalWords > 0 ? Math.Clamp(learned.Count / (float)totalWords, 0f, 1f) : 0f;
            if (frac > 0.01f)
            {
                var fill = new RectangleF(0, 1, Math.Max(8f, track.Width * frac), 8);
                using var fPath = SahrawiArtRenderer.CreateRoundedRect(fill, 4f);
                using var fBr = new LinearGradientBrush(fill, SahrawiPalette.Lagoon, SahrawiPalette.Gold, 0f);
                g.FillPath(fBr, fPath);
            }
        };
        hassaniBox.AddRow(masteryBar, 14);

        var wordsGrid = UiFactory.MakeGrid(33.33f, 33.33f, 33.33f);
        for (int i = 0; i < totalWords; i++)
        {
            var hw = DakhlaContentCatalog.HassaniWords[i];
            int col = i % 3;
            int row = i / 3;
            bool isLearned = learned.Contains(hw.Id);

            var wCard = UiFactory.MakeGridCard(
                isLearned ? Color.FromArgb(20, 56, 74) : SahrawiPalette.IndigoMid,
                isLearned ? SahrawiPalette.Emerald : Color.FromArgb(46, 78, 128),
                14);

            wCard.AddRow(UiFactory.MakeText($"{hw.Word} ({hw.Arabic})", 10.5f, FontStyle.Bold, Color.White), 3);
            wCard.AddRow(UiFactory.MakeText($"{DakhlaI18n.WordMeaning(hw)} · [{hw.Phonetic}]", 8.8f, FontStyle.Bold, SahrawiPalette.GoldSoft), 6);
            wCard.AddRow(UiFactory.MakeText(DakhlaI18n.WordTip(hw), 8.5f, FontStyle.Regular, Color.FromArgb(203, 213, 225)), 10);

            var btnRow = UiFactory.MakeFlowRow(0);
            var btnLearn = UiFactory.MakeButton(
                DakhlaI18n.T(isLearned ? "souk.btn_relisten" : "souk.btn_listen"),
                isLearned ? SahrawiPalette.Emerald : SahrawiPalette.Gold,
                isLearned ? Color.White : SahrawiPalette.IndigoDeep, 0, 32);
            btnLearn.Font = UiFactory.GetFont("Segoe UI", 8.5f, FontStyle.Bold);
            var hwCopy = hw;
            btnLearn.Click += (_, _) =>
            {
                bool newlyLearned = !_state.LearnedWordIds.Contains(hwCopy.Id);
                if (newlyLearned)
                {
                    _state.LearnedWordIds.Add(hwCopy.Id);
                    _onProgressChanged();
                }
                _audio.SpeakHassaniWord(hwCopy, _state.Language);
                if (newlyLearned) Rebuild();
            };
            btnRow.Controls.Add(btnLearn);

            if (!string.IsNullOrEmpty(hw.LinkedStageId))
            {
                string stId = hw.LinkedStageId;
                var btnStage = UiFactory.MakeButton("→", SahrawiPalette.IndigoDeep, SahrawiPalette.GoldSoft, 34, 32);
                btnStage.Click += (_, _) => _openStage(stId);
                btnRow.Controls.Add(btnStage);
            }

            wCard.AddRow(btnRow, 0);
            UiFactory.AddGridCell(wordsGrid, wCard, col, row, 12, 12);
        }
        hassaniBox.AddRow(wordsGrid, 0);
        AddSection(hassaniBox, 0);

        FinishLayout(resetScroll: false);
    }

    private void PopulateSoukGrid()
    {
        if (_soukGridHost is not TableLayoutPanel host) return;

        host.SuspendLayout();
        while (host.Controls.Count > 0)
        {
            var old = host.Controls[0];
            host.Controls.RemoveAt(0);
            old.Dispose();
        }
        host.RowStyles.Clear();
        host.RowCount = 0;

        var stats = DakhlaStateEngine.ComputeStats(_state);
        var purchased = _state.PurchasedSoukIds.ToHashSet();
        string q = _searchQuery.Trim();

        var items = DakhlaContentCatalog.SoukItems.Where(item =>
        {
            if (_category != "Tous" && item.Category != _category) return false;
            if (_onlyAffordable && (purchased.Contains(item.Id) || stats.AvailableSoukXp < item.CostXp)) return false;
            if (!string.IsNullOrEmpty(q))
            {
                string title = DakhlaI18n.SoukItemTitle(item);
                string desc = DakhlaI18n.SoukItemDesc(item);
                string origin = DakhlaI18n.SoukItemOrigin(item);
                if (!title.Contains(q, StringComparison.OrdinalIgnoreCase) &&
                    !desc.Contains(q, StringComparison.OrdinalIgnoreCase) &&
                    !origin.Contains(q, StringComparison.OrdinalIgnoreCase) &&
                    !item.HassaniSubtitle.Contains(q, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }
            return true;
        }).ToList();

        if (items.Count == 0)
        {
            var emptyCard = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 24, 24);
            emptyCard.AddRow(UiFactory.MakeText(DakhlaI18n.T("souk.empty_filter"), 11f, FontStyle.Bold, SahrawiPalette.SlateText), 10);
            var resetBtn = UiFactory.MakeButton(DakhlaI18n.T("souk.reset_filter"), SahrawiPalette.Indigo, Color.White, 0, 34);
            resetBtn.Click += (_, _) =>
            {
                _category = "Tous";
                _onlyAffordable = false;
                _searchQuery = string.Empty;
                Rebuild();
            };
            emptyCard.AddRow(resetBtn, 0);
            host.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            host.RowCount = 1;
            emptyCard.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            host.Controls.Add(emptyCard, 0, 0);
        }
        else
        {
            var soukGrid = UiFactory.MakeGrid(25f, 25f, 25f, 25f);
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                int col = i % 4;
                int row = i / 4;
                bool owned = purchased.Contains(item.Id);
                bool afford = stats.AvailableSoukXp >= item.CostXp;

                var card = UiFactory.MakeGridCard(Color.White, owned ? SahrawiPalette.Emerald : SahrawiPalette.BorderSand, 14);
                if (owned) card.AccentStripe = SahrawiPalette.Emerald;

                var artBox = new DoubleBufferedPanel
                {
                    Height = 128,
                    MinimumSize = new Size(0, 128),
                    BackColor = SahrawiPalette.SandBg,
                    Cursor = Cursors.Hand
                };
                var itemForPaint = item;
                bool ownedCopy = owned;
                artBox.Paint += (_, e) => SahrawiArtRenderer.DrawSoukCraftPhoto(
                    e.Graphics, new RectangleF(0, 0, artBox.Width - 1, artBox.Height - 1), itemForPaint.VisualType, 10f);
                artBox.Click += (_, _) => ShowInspectDialog(itemForPaint, ownedCopy, stats.AvailableSoukXp);
                card.AddRow(artBox, 8);

                var metaRow = UiFactory.MakeGrid(58f, 42f);
                UiFactory.AddGridCell(metaRow, UiFactory.MakeText(DakhlaI18n.SoukCategoryLabel(item.Category), 8.2f, FontStyle.Bold, SahrawiPalette.Amber), 0, 0, 6);
                var xpLbl = UiFactory.MakeMonoText($"{item.CostXp} XP", 9f, FontStyle.Bold, SahrawiPalette.Indigo);
                xpLbl.Anchor = AnchorStyles.Right;
                UiFactory.AddGridCell(metaRow, xpLbl, 1, 0, 0);
                card.AddRow(metaRow, 4);

                card.AddRow(UiFactory.MakeText(DakhlaI18n.SoukItemTitle(item), 10.2f, FontStyle.Bold, SahrawiPalette.Indigo), 3);
                card.AddRow(UiFactory.MakeText(item.HassaniSubtitle, 8.6f, FontStyle.Bold, SahrawiPalette.Lagoon), 6);
                card.AddRow(UiFactory.MakeText(DakhlaI18n.SoukItemDesc(item), 8.5f, FontStyle.Regular, SahrawiPalette.SlateText), 10);

                var btnGrid = UiFactory.MakeGrid(36f, 64f);
                var inspBtn = UiFactory.MakeFullWidthButton(DakhlaI18n.T("souk.inspect"), SahrawiPalette.SandSoft, SahrawiPalette.Indigo, 34);
                inspBtn.Font = UiFactory.GetFont("Segoe UI", 8.4f, FontStyle.Bold);
                inspBtn.Margin = new Padding(0);
                inspBtn.Click += (_, _) => ShowInspectDialog(itemForPaint, ownedCopy, stats.AvailableSoukXp);

                var actBtn = UiFactory.MakeFullWidthButton(
                    owned ? DakhlaI18n.T("souk.owned") : afford ? DakhlaI18n.T("souk.buy", item.CostXp) : DakhlaI18n.T("souk.missing", item.CostXp - stats.AvailableSoukXp),
                    owned ? Color.FromArgb(236, 253, 245) : afford ? SahrawiPalette.Indigo : SahrawiPalette.SandSoft,
                    owned ? SahrawiPalette.Emerald : afford ? Color.White : SahrawiPalette.SlateText,
                    34);
                actBtn.Font = UiFactory.GetFont("Segoe UI", 8.4f, FontStyle.Bold);
                actBtn.Margin = new Padding(0);
                actBtn.Enabled = !owned && afford;
                actBtn.Click += (_, _) => AcquireSoukItem(itemForPaint);

                UiFactory.AddGridCell(btnGrid, inspBtn, 0, 0, 6);
                UiFactory.AddGridCell(btnGrid, actBtn, 1, 0, 0);
                card.AddRow(btnGrid, 0);

                UiFactory.AddGridCell(soukGrid, card, col, row, 12, 12);
            }

            host.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            host.RowCount = 1;
            soukGrid.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            host.Controls.Add(soukGrid, 0, 0);
        }

        host.ResumeLayout(true);
    }

    private void AcquireSoukItem(SoukItem item)
    {
        if (_state.PurchasedSoukIds.Contains(item.Id)) return;
        _state.PurchasedSoukIds.Add(item.Id);
        _audio.PlayVictoryFanfare();
        _notify(DakhlaI18n.T("souk.acquired_toast", DakhlaI18n.SoukItemTitle(item)));
        _onProgressChanged();
        Rebuild();
    }

    private void ShowInspectDialog(SoukItem item, bool owned, int availableXp)
    {
        using var dlg = new Form
        {
            Text = DakhlaI18n.SoukItemTitle(item),
            Size = new Size(560, 560),
            MinimumSize = new Size(520, 520),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = SahrawiPalette.SandBg
        };

        var wrap = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 20, 18)
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(12)
        };
        wrap.AddRow(new SahrawiMotifStrip(darkTone: false), 10);

        var photoPanel = new DoubleBufferedPanel
        {
            Height = 200,
            MinimumSize = new Size(0, 200),
            BackColor = SahrawiPalette.SandBg
        };
        photoPanel.Paint += (_, e) => SahrawiArtRenderer.DrawSoukCraftPhoto(
            e.Graphics, new RectangleF(0, 0, photoPanel.Width - 1, photoPanel.Height - 1), item.VisualType, 12f);
        wrap.AddRow(photoPanel, 12);

        wrap.AddRow(UiFactory.MakeMonoText($"{DakhlaI18n.SoukCategoryLabel(item.Category)} · {item.HassaniSubtitle} · {item.CostXp} XP",
            9f, FontStyle.Bold, SahrawiPalette.Amber), 4);
        wrap.AddRow(UiFactory.MakeText(DakhlaI18n.SoukItemTitle(item), 15f, FontStyle.Bold, SahrawiPalette.Indigo), 6);
        wrap.AddRow(UiFactory.MakeText(DakhlaI18n.SoukItemDesc(item), 9.5f, FontStyle.Regular, SahrawiPalette.SlateText), 10);

        wrap.AddRow(UiFactory.MakeMonoText(DakhlaI18n.T("souk.origin_label"), 8.5f, FontStyle.Bold, SahrawiPalette.Lagoon), 2);
        wrap.AddRow(UiFactory.MakeText(DakhlaI18n.SoukItemOrigin(item), 9.5f, FontStyle.Bold, SahrawiPalette.Indigo), 12);

        wrap.AddRow(UiFactory.MakeMonoText(DakhlaI18n.T("souk.progress_xp", Math.Min(availableXp, item.CostXp), item.CostXp),
            8.8f, FontStyle.Bold, SahrawiPalette.SlateText), 4);

        var xpBar = new DoubleBufferedPanel { Height = 10, MinimumSize = new Size(0, 10), BackColor = Color.White };
        xpBar.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var track = new RectangleF(0, 1, Math.Max(40, xpBar.Width - 2), 8);
            using var tPath = SahrawiArtRenderer.CreateRoundedRect(track, 4f);
            using var tBr = new SolidBrush(SahrawiPalette.SandSoft);
            g.FillPath(tBr, tPath);
            float frac = item.CostXp > 0 ? Math.Clamp(availableXp / (float)item.CostXp, 0f, 1f) : 1f;
            if (frac > 0.01f)
            {
                var fill = new RectangleF(0, 1, Math.Max(8f, track.Width * frac), 8);
                using var fPath = SahrawiArtRenderer.CreateRoundedRect(fill, 4f);
                using var fBr = new SolidBrush(owned || availableXp >= item.CostXp ? SahrawiPalette.Emerald : SahrawiPalette.Amber);
                g.FillPath(fBr, fPath);
            }
        };
        wrap.AddRow(xpBar, 14);

        var btnRow = UiFactory.MakeGrid(62f, 38f);
        bool afford = availableXp >= item.CostXp;
        var buyBtn = UiFactory.MakeFullWidthButton(
            owned ? DakhlaI18n.T("souk.owned") : afford ? DakhlaI18n.T("souk.buy", item.CostXp) : DakhlaI18n.T("souk.missing", item.CostXp - availableXp),
            owned ? Color.FromArgb(236, 253, 245) : afford ? SahrawiPalette.Indigo : SahrawiPalette.SandSoft,
            owned ? SahrawiPalette.Emerald : afford ? Color.White : SahrawiPalette.SlateText,
            36);
        buyBtn.Enabled = !owned && afford;
        buyBtn.Margin = new Padding(0);
        buyBtn.Click += (_, _) =>
        {
            dlg.DialogResult = DialogResult.OK;
            dlg.Close();
            AcquireSoukItem(item);
        };

        var closeBtn = UiFactory.MakeFullWidthButton(DakhlaI18n.T("souk.close"), SahrawiPalette.SandSoft, SahrawiPalette.Indigo, 36);
        closeBtn.Margin = new Padding(0);
        closeBtn.Click += (_, _) => dlg.Close();

        UiFactory.AddGridCell(btnRow, buyBtn, 0, 0, 8);
        UiFactory.AddGridCell(btnRow, closeBtn, 1, 0, 0);
        wrap.AddRow(btnRow, 0);

        dlg.Padding = new Padding(12);
        dlg.Controls.Add(wrap);
        dlg.ShowDialog(FindForm());
    }
}
