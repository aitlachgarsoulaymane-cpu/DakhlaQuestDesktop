using DakhlaQuest.Audio;
using DakhlaQuest.Graphics;
using DakhlaQuest.Models;
using DakhlaQuest.Services;

namespace DakhlaQuest.Views;

public sealed class OverviewView : ScrollablePagePanel
{
    private readonly DakhlaProgressState _state;
    private readonly HassaniAudioEngine _audio;
    private readonly Action<string> _navigate;
    private readonly Action<string> _openStage;
    private readonly Action<string> _openVideo;
    private string _selectedWordId = DakhlaContentCatalog.HassaniWords[0].Id;

    private readonly System.Windows.Forms.Timer _animTimer;
    private float _animPhase;
    private readonly List<Control> _animatedCanvases = new();
    private readonly ToolTip _tips = new();

    public OverviewView(
        DakhlaProgressState state,
        HassaniAudioEngine audio,
        Action<string> navigate,
        Action<string> openStage,
        Action<string> openVideo)
    {
        _state = state;
        _audio = audio;
        _navigate = navigate;
        _openStage = openStage;
        _openVideo = openVideo;

        _animTimer = new System.Windows.Forms.Timer { Interval = 45 };
        _animTimer.Tick += (_, _) =>
        {
            _animPhase += 0.045f;
            foreach (var c in _animatedCanvases)
            {
                if (!c.IsDisposed) c.Invalidate();
            }
        };
        VisibleChanged += (_, _) => _animTimer.Enabled = Visible;

        Rebuild();
        _animTimer.Start();
    }

    public void Rebuild()
    {
        _tips.RemoveAll();
        ClearSections();
        _animatedCanvases.Clear();

        var stats = DakhlaStateEngine.ComputeStats(_state);
        var recommended = DakhlaStateEngine.GetRecommendedStages(_state.Profile);
        var board = DakhlaStateEngine.BuildRankedLeaderboard(_state, "xp");
        int myIdx = board.FindIndex(e => e.IsCurrentUser);

        string rankText = myIdx >= 0 ? $"#{myIdx + 1} / {board.Count}" : DakhlaI18n.T("ov.unranked");
        string greeting = _state.Profile != null
            ? DakhlaI18n.T("ov.title_user", _state.Profile.Pseudonyme)
            : DakhlaI18n.T("ov.title_default");

        var hero = new HomeHeroBanner
        {
            PhaseSource = () => _animPhase,
            Avatar = _state.Profile?.Avatar,
            ProgressPct = stats.CompletionPct,
            Eyebrow = DakhlaI18n.T("ov.eyebrow"),
            Title = greeting,
            Subtitle = DakhlaI18n.T(_state.Profile != null ? "ov.sub_user" : "ov.sub_default"),
            CaptionTop = DakhlaI18n.T("ov.hero_cap1"),
            CaptionBottom = DakhlaI18n.T("ov.hero_cap2")
        };
        hero.Buttons.Add(new HeroButtonSpec
        {
            Text = DakhlaI18n.T(_state.Profile != null ? "ov.cta_resume" : "ov.cta_start"),
            Primary = true,
            OnClick = () => _navigate(_state.Profile != null ? "stages" : "profile")
        });
        hero.Buttons.Add(new HeroButtonSpec { Text = DakhlaI18n.T("ov.cta_map"), OnClick = () => _navigate("map") });
        hero.Buttons.Add(new HeroButtonSpec { Text = DakhlaI18n.T("ov.cta_games"), OnClick = () => _navigate("games") });
        hero.Buttons.Add(new HeroButtonSpec { Text = DakhlaI18n.T("ov.cta_souk"), OnClick = () => _navigate("souk") });
        hero.Buttons.Add(new HeroButtonSpec { Text = DakhlaI18n.T("ov.cta_plan"), OnClick = () => _navigate("planner") });

        hero.Stats.Add(new HeroStatSpec
        {
            Title = DakhlaI18n.T("ov.kpi1"),
            Value = $"{stats.CompletedCount} / {stats.TotalStages}",
            Sub = $"{stats.CompletionPct} % · {stats.SuccessRatePct} %",
            Accent = Color.FromArgb(56, 189, 248),
            OnClick = () => _navigate("stages")
        });
        hero.Stats.Add(new HeroStatSpec
        {
            Title = DakhlaI18n.T("ov.kpi2"),
            Value = $"{stats.UnlockedBadgeCodes.Count} / {stats.TotalBadgesCount}",
            Sub = DakhlaI18n.T("ov.kpi2_sub"),
            Accent = SahrawiPalette.Gold,
            OnClick = () => _navigate("badges")
        });
        hero.Stats.Add(new HeroStatSpec
        {
            Title = DakhlaI18n.T("ov.kpi3"),
            Value = rankText,
            Sub = DakhlaI18n.T("ov.kpi3_sub"),
            Accent = Color.FromArgb(52, 211, 153),
            OnClick = () => _navigate("leaderboard")
        });
        hero.Stats.Add(new HeroStatSpec
        {
            Title = DakhlaI18n.T("ov.kpi4"),
            Value = $"{stats.TotalXp} XP",
            Sub = DakhlaI18n.T("ov.kpi4_sub", stats.AvailableSoukXp),
            Accent = SahrawiPalette.GoldSoft,
            OnClick = () => _navigate("souk")
        });
        _animatedCanvases.Add(hero);
        AddSection(hero, 4);

        var noteCard = new BorderedCard(SahrawiPalette.SandBg, SahrawiPalette.SandBg, 4, 0) { Margin = new Padding(0) };
        noteCard.AddRow(UiFactory.MakeText(DakhlaI18n.T("ov.disclaimer"), 8.2f, FontStyle.Regular, SahrawiPalette.SlateText), 0);
        AddSection(noteCard, 16);

        var qHead = UiFactory.MakeGrid(70f, 30f);
        var qHeadL = new BorderedCard(SahrawiPalette.SandBg, SahrawiPalette.SandBg, 0, 0) { Margin = new Padding(0) };
        qHeadL.AddRow(UiFactory.MakeText(DakhlaI18n.T("ov.quests_eye"), 9f, FontStyle.Bold, SahrawiPalette.Amber), 2);
        qHeadL.AddRow(UiFactory.MakeText(DakhlaI18n.T("ov.quests_hdr"), 14f, FontStyle.Bold, SahrawiPalette.Indigo), 0);
        var qMapLink = new LinkLabel
        {
            Text = DakhlaI18n.T("ov.quests_map"),
            UseMnemonic = false,
            AutoSize = true,
            TextAlign = ContentAlignment.TopRight,
            LinkColor = SahrawiPalette.Amber,
            ActiveLinkColor = SahrawiPalette.Gold,
            LinkBehavior = LinkBehavior.HoverUnderline,
            Font = UiFactory.GetFont("Segoe UI", 9.5f, FontStyle.Bold)
        };
        qMapLink.Click += (_, _) => _navigate("map");
        UiFactory.AddGridCell(qHead, qHeadL, 0, 0, 12);
        UiFactory.AddGridCell(qHead, qMapLink, 1);
        AddSection(qHead, 10);

        var questsGrid = UiFactory.MakeGrid(25f, 25f, 25f, 25f);
        for (int i = 0; i < recommended.Count; i++)
        {
            var st = recommended[i];
            bool done = _state.StageResults.TryGetValue(st.Id, out var res) && res.Completed;
            string qPhoto = st.Theme switch
            {
                InterestTheme.Lagune => "lagune",
                InterestTheme.Biodiversite => "biodiversite",
                InterestTheme.Patrimoine => "patrimoine",
                _ => "littoral"
            };
            string qStageId = st.Id;
            var tile = new QuestPhotoTile
            {
                PhotoKey = qPhoto,
                Badge = HomeGfx.Ltr($"{(done ? "✓" : "0" + (i + 1))} · +{st.XpReward} XP"),
                Title = DakhlaI18n.StageTitle(st),
                Zone = DakhlaI18n.StageZoneLabel(st),
                ActionText = DakhlaI18n.T(done ? "ov.quest_done" : "ov.quest_go"),
                Done = done,
                PhaseSource = () => _animPhase,
                OnActivate = () => _openStage(qStageId)
            };
            _tips.SetToolTip(tile, DakhlaI18n.StageSummary(st));
            _animatedCanvases.Add(tile);
            UiFactory.AddGridCell(questsGrid, tile, i, 0, 12);
        }
        AddSection(questsGrid, 16);

        AddSection(BuildRewardRoadmap(stats, board.Count), 16);

        var heritage = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.IndigoDeep, 22, 16);
        heritage.AddRow(new SahrawiMotifStrip(darkTone: true), 10);

        var herHeadGrid = UiFactory.MakeGrid(62f, 38f);
        var herHeadLeft = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.Indigo, 0, 0) { Margin = new Padding(0) };
        herHeadLeft.AddRow(UiFactory.MakeText(DakhlaI18n.T("ov.her_eye"), 9f, FontStyle.Bold, SahrawiPalette.GoldSoft), 2);
        herHeadLeft.AddRow(UiFactory.MakeText(DakhlaI18n.T("ov.her_title"), 15f, FontStyle.Bold, Color.White), 0);

        var herHeadBtns = UiFactory.MakeFlowRow(0);
        herHeadBtns.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        var btnTidinit = UiFactory.MakeButton(DakhlaI18n.T("ov.btn_tidinit"), SahrawiPalette.Lagoon, Color.White);
        btnTidinit.Click += (_, _) => _navigate("instrument");
        herHeadBtns.Controls.Add(btnTidinit);
        var btnPat = UiFactory.MakeButton(DakhlaI18n.T("ov.btn_pat"), SahrawiPalette.Gold, SahrawiPalette.Indigo);
        btnPat.Click += (_, _) => _openStage("stage-patrimoine");
        herHeadBtns.Controls.Add(btnPat);

        UiFactory.AddGridCell(herHeadGrid, herHeadLeft, 0, 0, 12);
        UiFactory.AddGridCell(herHeadGrid, herHeadBtns, 1, 0, 0);
        heritage.AddRow(herHeadGrid, 12);

        var tradGrid = UiFactory.MakeGrid(33.33f, 33.33f, 33.33f);
        var traditions = new (string Kind, string T, string D)[]
        {
            ("deraa", DakhlaI18n.T("ov.trad1_t"), DakhlaI18n.T("ov.trad1_d")),
            ("tea3", DakhlaI18n.T("ov.trad2_t"), DakhlaI18n.T("ov.trad2_d")),
            ("brass", DakhlaI18n.T("ov.trad3_t"), DakhlaI18n.T("ov.trad3_d"))
        };
        for (int i = 0; i < traditions.Length; i++)
        {
            string kind = traditions[i].Kind;
            var tCol = new BorderedCard(SahrawiPalette.IndigoMid, SahrawiPalette.Lagoon, 14, 12) { Margin = new Padding(0) };
            var tRow = UiFactory.MakeGrid(28f, 72f);

            var artMini = new DoubleBufferedPanel { Size = new Size(56, 56), MinimumSize = new Size(56, 56), BackColor = SahrawiPalette.IndigoMid };
            artMini.Paint += (_, e) => SahrawiArtRenderer.DrawTraditionIcon(e.Graphics, new RectangleF(0, 0, artMini.Width, artMini.Height), kind, _animPhase);
            _animatedCanvases.Add(artMini);

            var txtMini = new BorderedCard(SahrawiPalette.IndigoMid, SahrawiPalette.IndigoMid, 0, 0) { Margin = new Padding(0) };
            txtMini.AddRow(UiFactory.MakeText(traditions[i].T, 9.8f, FontStyle.Bold, SahrawiPalette.GoldSoft), 4);
            txtMini.AddRow(UiFactory.MakeText(traditions[i].D, 8.8f, FontStyle.Regular, Color.FromArgb(226, 232, 240)), 0);

            UiFactory.AddGridCell(tRow, artMini, 0, 0, 10);
            UiFactory.AddGridCell(tRow, txtMini, 1, 0, 0);
            tCol.AddRow(tRow, 0);

            UiFactory.AddGridCell(tradGrid, tCol, i, 0, 12);
        }
        heritage.AddRow(tradGrid, 12);

        heritage.AddRow(UiFactory.MakeText(DakhlaI18n.T("ov.voc_prompt"), 9f, FontStyle.Bold, SahrawiPalette.GoldSoft), 6);
        var wordsRow = UiFactory.MakeFlowRow(8);
        foreach (var hw in DakhlaContentCatalog.HassaniWords.Take(6))
        {
            bool sel = hw.Id == _selectedWordId;
            string shortMeaning = DakhlaI18n.WordMeaning(hw).Split('/')[0].Trim();
            var wb = UiFactory.MakeButton($"{hw.Word} · {shortMeaning}",
                sel ? SahrawiPalette.Gold : SahrawiPalette.IndigoMid,
                sel ? SahrawiPalette.Indigo : Color.White, 0, 32);
            var hwCopy = hw;
            wb.Click += (_, _) =>
            {
                _selectedWordId = hwCopy.Id;
                _audio.SpeakHassaniWord(hwCopy, _state.Language);
                Rebuild();
            };
            wordsRow.Controls.Add(wb);
        }
        var activeWord = DakhlaContentCatalog.HassaniWords.FirstOrDefault(w => w.Id == _selectedWordId)
                         ?? DakhlaContentCatalog.HassaniWords[0];
        var btnSpeakWord = UiFactory.MakeButton(DakhlaI18n.T("ov.voc_speak"), SahrawiPalette.Lagoon, Color.White, 0, 32);
        btnSpeakWord.Click += (_, _) => _audio.SpeakHassaniWord(activeWord, _state.Language);
        wordsRow.Controls.Add(btnSpeakWord);
        heritage.AddRow(wordsRow, 6);

        heritage.AddRow(UiFactory.MakeText($"{activeWord.Arabic}  ·  [{activeWord.Phonetic}]  —  {DakhlaI18n.WordMeaning(activeWord)} · {DakhlaI18n.WordTip(activeWord)}",
            9.5f, FontStyle.Regular, Color.FromArgb(241, 245, 249)), 0);

        AddSection(heritage, 14);

        var videoCard = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 20, 16)
        {
            AccentStripe = SahrawiPalette.Lagoon
        };
        var vidHead = UiFactory.MakeGrid(70f, 30f);
        var vidHeadL = new BorderedCard(Color.White, Color.White, 0, 0) { Margin = new Padding(0) };
        vidHeadL.AddRow(UiFactory.MakeText(DakhlaI18n.T("ov.vid_eye"), 9f, FontStyle.Bold, SahrawiPalette.Amber), 2);
        vidHeadL.AddRow(UiFactory.MakeText(DakhlaI18n.T("ov.vid_title"), 13.5f, FontStyle.Bold, SahrawiPalette.Indigo), 0);

        var btnOpenCinema = UiFactory.MakeButton(DakhlaI18n.T("ov.vid_btn"), SahrawiPalette.Indigo, Color.White);
        btnOpenCinema.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        btnOpenCinema.Click += (_, _) => _navigate("videos");

        UiFactory.AddGridCell(vidHead, vidHeadL, 0, 0, 12);
        UiFactory.AddGridCell(vidHead, btnOpenCinema, 1, 0, 0);
        videoCard.AddRow(vidHead, 10);

        var vidGrid = UiFactory.MakeGrid(25f, 25f, 25f, 25f);
        for (int i = 0; i < DakhlaContentCatalog.DocumentaryVideos.Count; i++)
        {
            var vid = DakhlaContentCatalog.DocumentaryVideos[i];
            var vTile = UiFactory.MakeGridCard(SahrawiPalette.SandBg, SahrawiPalette.BorderSand, 10);
            vTile.Cursor = Cursors.Hand;

            var thumb = new DoubleBufferedPanel { Height = 110, Dock = DockStyle.Top, BackColor = SahrawiPalette.IndigoDeep, Cursor = Cursors.Hand };
            string vidPhoto = SahrawiArtRenderer.ResolveVideoPosterKey(vid.Id);
            thumb.Paint += (_, e) =>
            {
                if (thumb.Width < 4 || thumb.Height < 4) return;
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                var r = new RectangleF(0, 0, thumb.Width, thumb.Height);
                float p = 0.5f + 0.5f * MathF.Sin(_animPhase * 0.5f);
                if (!SahrawiArtRenderer.DrawPhotoCover(g, r, vidPhoto, 1.02f + p * 0.05f, (p - 0.5f) * 0.02f))
                {
                    SahrawiArtRenderer.RenderDocumentaryFrame(
                        g, r, vid, vid.Scenes[0], p, _animPhase, Array.Empty<DocParticle>(), showOverlayText: false);
                }
                using var tint = new SolidBrush(Color.FromArgb(40, 11, 28, 54));
                g.FillRectangle(tint, r);
                using var playBg = new SolidBrush(Color.FromArgb(235, 255, 255, 255));
                g.FillEllipse(playBg, thumb.Width / 2f - 17, thumb.Height / 2f - 17, 34, 34);
                using var indBr = new SolidBrush(SahrawiPalette.Indigo);
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("▶", UiFactory.GetFont("Segoe UI", 10.5f, FontStyle.Bold), indBr, new RectangleF(thumb.Width / 2f - 16, thumb.Height / 2f - 16, 34, 34), sf);
            };
            _animatedCanvases.Add(thumb);
            vTile.AddRow(thumb, 8);
            vTile.AddRow(UiFactory.MakeText($"{DakhlaI18n.VideoCategory(vid)} · {vid.DurationLabel}", 8.2f, FontStyle.Bold, SahrawiPalette.Amber), 2);
            vTile.AddRow(UiFactory.MakeText(DakhlaI18n.VideoTitle(vid), 9.2f, FontStyle.Bold, SahrawiPalette.Indigo), 0);

            string vidId = vid.Id;
            void OpenVid(object? s, EventArgs e) => _openVideo(vidId);
            vTile.Click += OpenVid;
            thumb.Click += OpenVid;
            foreach (Control c in vTile.Controls) c.Click += OpenVid;
            UiFactory.AddGridCell(vidGrid, vTile, i, 0, 12);
        }
        videoCard.AddRow(vidGrid, 0);
        AddSection(videoCard, 14);

        var bottomGrid = UiFactory.MakeGrid(56f, 44f);

        var misCard = UiFactory.MakeGridCard(Color.White, SahrawiPalette.BorderSand, 18);
        misCard.AccentStripe = SahrawiPalette.Emerald;
        misCard.AddRow(UiFactory.MakeText(DakhlaI18n.T("ov.mis_hdr"), 11.5f, FontStyle.Bold, SahrawiPalette.Indigo), 10);
        for (int i = 0; i < DakhlaContentCatalog.WelcomeMissions.Count; i++)
        {
            var m = DakhlaContentCatalog.WelcomeMissions[i];
            bool done = stats.MissionStatus.GetValueOrDefault(m.Id);
            var row = UiFactory.MakeGrid(76f, 24f);
            row.Margin = new Padding(0, 0, 0, 8);
            UiFactory.AddGridCell(row, UiFactory.MakeText((done ? "✓ " : "◆ ") + DakhlaI18n.MissionTitle(m), 9.2f, FontStyle.Bold,
                done ? SahrawiPalette.Emerald : SahrawiPalette.Indigo), 0, 0, 8);
            var xpLbl = UiFactory.MakeMonoText(done ? DakhlaI18n.T("ov.mis_done") : $"+{m.XpBonus} XP", 9f, FontStyle.Bold,
                done ? SahrawiPalette.Emerald : SahrawiPalette.Amber);
            xpLbl.Anchor = AnchorStyles.Right;
            UiFactory.AddGridCell(row, xpLbl, 1, 0, 0);
            misCard.AddRow(row, 6);
        }

        var podCard = UiFactory.MakeGridCard(Color.White, SahrawiPalette.BorderSand, 18);
        podCard.AccentStripe = SahrawiPalette.Gold;
        var podHead = UiFactory.MakeGrid(65f, 35f);
        UiFactory.AddGridCell(podHead, UiFactory.MakeText(DakhlaI18n.T("ov.pod_hdr"), 11.5f, FontStyle.Bold, SahrawiPalette.Indigo), 0);
        var podLink = new LinkLabel
        {
            Text = DakhlaI18n.T("ov.pod_all"),
            UseMnemonic = false,
            Anchor = AnchorStyles.Right,
            AutoSize = true,
            LinkColor = SahrawiPalette.Amber,
            Font = UiFactory.GetFont("Segoe UI", 9f, FontStyle.Bold)
        };
        podLink.Click += (_, _) => _navigate("leaderboard");
        UiFactory.AddGridCell(podHead, podLink, 1);
        podCard.AddRow(podHead, 10);

        for (int i = 0; i < Math.Min(4, board.Count); i++)
        {
            var entry = board[i];
            string name = entry.IsCurrentUser ? $"{entry.Pseudonyme} {DakhlaI18n.T("pass.you")}" : entry.Pseudonyme;
            var row = UiFactory.MakeGrid(12f, 14f, 52f, 22f);
            row.Margin = new Padding(0, 0, 0, 8);
            UiFactory.AddGridCell(row, UiFactory.MakeMonoText($"#{i + 1}", 9.2f, FontStyle.Bold, i == 0 ? SahrawiPalette.Amber : SahrawiPalette.SlateText), 0, 0, 4);

            var miniAv = new DoubleBufferedPanel { Size = new Size(28, 28), MinimumSize = new Size(28, 28), BackColor = Color.White };
            var avCfg = entry.Avatar ?? (entry.IsCurrentUser ? _state.Profile?.Avatar : new SahrawiAvatarConfig
            {
                FabricColor = i switch { 0 => "indigo", 1 => "turquoise", 2 => "sable", _ => "bordeaux" },
                Headwear = i % 2 == 0 ? "cheche" : "couronne"
            });
            miniAv.Paint += (_, e) => SahrawiArtRenderer.DrawSahrawiAvatar(e.Graphics, 14, 14, 13, avCfg);
            UiFactory.AddGridCell(row, miniAv, 1, 0, 6);

            UiFactory.AddGridCell(row, UiFactory.MakeText($"{name} · {entry.OriginCity}", 9.2f, FontStyle.Bold,
                entry.IsCurrentUser ? SahrawiPalette.Lagoon : SahrawiPalette.Indigo), 2, 0, 6);
            var xpLbl = UiFactory.MakeMonoText($"{entry.TotalXp} XP", 9.2f, FontStyle.Bold, SahrawiPalette.Amber);
            xpLbl.Anchor = AnchorStyles.Right;
            UiFactory.AddGridCell(row, xpLbl, 3, 0, 0);
            podCard.AddRow(row, 6);
        }

        UiFactory.AddGridCell(bottomGrid, misCard, 0, 0, 14);
        UiFactory.AddGridCell(bottomGrid, podCard, 1, 0, 0);
        AddSection(bottomGrid, 0);

        FinishLayout(resetScroll: true);
    }

    private RewardRoadmap BuildRewardRoadmap(ComputedStats stats, int boardCount)
    {
        BadgeDefinition? B(string code) => DakhlaContentCatalog.Badges.FirstOrDefault(b => b.Code == code);
        int Bonus(string code, int fallback)
        {
            int v = B(code)?.BonusXp ?? 0;
            return v > 0 ? v : fallback;
        }
        bool Has(string code) => stats.UnlockedBadgeCodes.Contains(code);

        var missions = DakhlaContentCatalog.WelcomeMissions;
        var defs = new (string MissionId, string BadgeCode, string DescKey, string Target)[]
        {
            ("mission-profil", "DKL-PRF-00", "ov.road_d1", "profile"),
            ("mission-prefere", "DKL-PRE-05", "ov.road_d2", "stages"),
            ("mission-precision", "DKL-ACC-06", "ov.road_d3", "stages"),
            ("mission-passeport", "DKL-P01-MASTER", "ov.road_d4", "stages")
        };

        var road = new RewardRoadmap
        {
            PhaseSource = () => _animPhase,
            Eyebrow = DakhlaI18n.T("ov.road_eye"),
            Heading = DakhlaI18n.T("ov.road_hdr"),
            CounterText = HomeGfx.Ltr($"{stats.UnlockedBadgeCodes.Count} / {stats.TotalBadgesCount}") + "  ·  " + HomeGfx.Ltr($"{stats.TotalXp} XP"),
            NextTagText = DakhlaI18n.T("ov.road_next_tag"),
            GotText = DakhlaI18n.T("ov.road_got"),
            MoreText = DakhlaI18n.T("ov.road_more"),
            GoText = DakhlaI18n.T("ov.road_go")
        };
        road.StepWordFormat = DakhlaI18n.T("ov.road_step_fmt");

        int nextIdx = -1;
        for (int i = 0; i < defs.Length; i++)
        {
            var d = defs[i];
            var m = missions.FirstOrDefault(x => x.Id == d.MissionId);
            bool done = stats.MissionStatus.GetValueOrDefault(d.MissionId);
            if (!done && nextIdx < 0) nextIdx = i;
            string target = d.Target;
            road.Steps.Add(new RoadStepSpec
            {
                Title = m != null ? DakhlaI18n.MissionTitle(m) : d.MissionId,
                Desc = DakhlaI18n.T(d.DescKey),
                Xp = m?.XpBonus ?? 0,
                Badge = B(d.BadgeCode),
                Done = done,
                OnClick = () => _navigate(target)
            });
        }
        road.NextIndex = nextIdx;

        road.Extras.Add(new RoadExtraSpec { Text = "🎮 " + DakhlaI18n.T("ov.road_x1"), Xp = Bonus("DKL-EXP-09", 250), Done = Has("DKL-EXP-09"), OnClick = () => _navigate("games") });
        road.Extras.Add(new RoadExtraSpec { Text = "♪ " + DakhlaI18n.T("ov.road_x2"), Xp = Bonus("DKL-MUS-10", 120), Done = Has("DKL-MUS-10"), OnClick = () => _navigate("instrument") });
        road.Extras.Add(new RoadExtraSpec { Text = "⚡ " + DakhlaI18n.T("ov.road_x3"), Xp = Bonus("DKL-CHR-11", 100), Done = Has("DKL-CHR-11"), OnClick = () => _navigate("games") });
        road.Extras.Add(new RoadExtraSpec { Text = "🛍 " + DakhlaI18n.T("ov.road_x4"), Xp = Bonus("DKL-SOU-12", 100), Done = Has("DKL-SOU-12"), OnClick = () => _navigate("souk") });

        if (nextIdx >= 0)
        {
            var step = road.Steps[nextIdx];
            road.CalloutText = DakhlaI18n.T("ov.road_next", step.Title, step.Xp);
            string tgt = defs[nextIdx].Target;
            road.NextAction = () => _navigate(_state.Profile == null ? "profile" : tgt);
        }
        else
        {
            road.CalloutText = DakhlaI18n.T("ov.road_all");
        }

        _animatedCanvases.Add(road);
        return road;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _animTimer.Stop();
            _animTimer.Dispose();
            _tips.Dispose();
        }
        base.Dispose(disposing);
    }
}
