using System.Drawing.Drawing2D;
using DakhlaQuest.Audio;
using DakhlaQuest.Graphics;
using DakhlaQuest.Models;
using DakhlaQuest.Services;
using DakhlaQuest.Views;

namespace DakhlaQuest;

public sealed class MainForm : Form
{
    private readonly DakhlaProgressState _state;
    private readonly HassaniAudioEngine _audio = new();

    private Panel _headerBar = null!;
    private Panel _sidebar = null!;
    private Panel _contentHost = null!;
    private DoubleBufferedPanel _sidebarProfileCard = null!;
    private DoubleBufferedPanel _sidebarProgressBar = null!;
    private Label _lblTopSectionTitle = null!;
    private Label _lblStatsBadge = null!;
    private Button _btnMusicToggle = null!;
    private Button _btnQuickSave = null!;
    private readonly Dictionary<SoundscapeMode, Button> _modeButtons = new();
    private readonly Dictionary<AppLanguage, Button> _langButtons = new();
    private readonly Dictionary<string, Label> _navGroupLabels = new();
    private TrackBar _volSlider = null!;
    private DoubleBufferedPanel _audioVizPanel = null!;
    private float _headerWavePhase;
    private readonly System.Windows.Forms.Timer _headerAnimTimer = new() { Interval = 65 };
    private Label _toastBanner = null!;
    private readonly System.Windows.Forms.Timer _toastTimer = new() { Interval = 3400 };

    private readonly List<SidebarNavItem> _navItems = new();
    private readonly HashSet<string> _dirtyViews = new();
    private HashSet<string> _knownBadges = new();
    private readonly Queue<BadgeDefinition> _celebrations = new();
    private bool _celebrating;

    private string _activeView = "overview";
    private OverviewView? _overviewView;
    private ProfileView? _profileView;
    private PeninsulaMapView? _mapView;
    private StagesView? _stagesView;
    private VideoStudioView? _videoView;
    private GamesHubView? _gamesView;
    private SoukAndHassaniView? _soukView;
    private PlannerView? _plannerView;
    private PassportAndCommunityView? _badgesView;
    private PassportAndCommunityView? _leaderboardView;
    private PassportAndCommunityView? _passportView;

    public MainForm()
    {
        if (File.Exists(DakhlaStateEngine.DefaultSavePath))
        {
            try { _state = DakhlaStateEngine.LoadProgress(DakhlaStateEngine.DefaultSavePath); }
            catch { _state = new DakhlaProgressState(); }
        }
        else
        {
            _state = new DakhlaProgressState();
        }
        DakhlaI18n.Current = _state.Language;
        _knownBadges = DakhlaStateEngine.ComputeStats(_state).UnlockedBadgeCodes.ToHashSet();

        DoubleBuffered = true;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);

        var workArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1440, 900);
        Text = DakhlaI18n.T("app.window_title");
        Size = new Size(Math.Min(1400, workArea.Width - 28), Math.Min(910, workArea.Height - 28));
        MinimumSize = new Size(1120, 720);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = SahrawiPalette.SandBg;
        KeyPreview = true;

        _toastTimer.Tick += (_, _) =>
        {
            _toastTimer.Stop();
            _toastBanner.Visible = false;
        };

        _headerAnimTimer.Tick += (_, _) =>
        {
            _headerWavePhase += _audio.IsMusicPlaying ? 0.30f : 0.08f;
            if (_audioVizPanel is { IsDisposed: false }) _audioVizPanel.Invalidate();
        };
        _headerAnimTimer.Start();

        BuildShell();
        NavigateTo("overview");
    }

    private void BuildShell()
    {
        // 1. Barre supérieure compacte (AutoSize DPI-safe : titre de la vue active + lecteur Azawan + sauvegarde)
        _headerBar = new Panel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = SahrawiPalette.Indigo
        };

        var topStrip = new SahrawiMotifStrip(darkTone: true) { Height = 8, Dock = DockStyle.Top };

        var headerLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(18, 7, 18, 9),
            BackColor = SahrawiPalette.Indigo
        };
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var leftHeader = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Anchor = AnchorStyles.Left,
            BackColor = SahrawiPalette.Indigo,
            Margin = new Padding(0)
        };
        _lblTopSectionTitle = UiFactory.MakeText("Accueil · Presqu'île de Dakhla", 11.5f, FontStyle.Bold, Color.White);
        _lblTopSectionTitle.Margin = new Padding(0, 0, 0, 2);
        _lblStatsBadge = UiFactory.MakeMonoText("", 8.6f, FontStyle.Bold, SahrawiPalette.GoldSoft);
        _lblStatsBadge.Margin = new Padding(0, 0, 0, 1);
        leftHeader.Controls.Add(_lblTopSectionTitle);
        leftHeader.Controls.Add(_lblStatsBadge);
        headerLayout.Controls.Add(leftHeader, 0, 0);

        var rightAudio = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Anchor = AnchorStyles.Right,
            BackColor = SahrawiPalette.Indigo,
            Margin = new Padding(12, 2, 0, 0)
        };

        _audioVizPanel = new DoubleBufferedPanel
        {
            Size = new Size(62, 30),
            Margin = new Padding(0, 3, 8, 2),
            BackColor = SahrawiPalette.IndigoDeep
        };
        _audioVizPanel.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using var rim = new Pen(SahrawiPalette.IndigoMid, 1.2f);
            g.DrawRectangle(rim, 0, 0, _audioVizPanel.Width - 1, _audioVizPanel.Height - 1);
            int bars = 9;
            float bw = 4f;
            float gap = 2.4f;
            float startX = 4f;
            for (int i = 0; i < bars; i++)
            {
                float norm = _audio.IsMusicPlaying
                    ? 0.28f + 0.72f * (0.5f + 0.5f * MathF.Sin(_headerWavePhase * 1.4f + i * 0.85f))
                    : 0.16f + 0.14f * MathF.Sin(_headerWavePhase + i * 0.6f);
                float bh = Math.Max(4f, norm * (_audioVizPanel.Height - 8f));
                Color c = _audio.IsMusicPlaying
                    ? (i % 2 == 0 ? SahrawiPalette.Gold : Color.FromArgb(56, 189, 248))
                    : Color.FromArgb(100, 116, 139);
                using var br = new SolidBrush(c);
                g.FillRectangle(br, startX + i * (bw + gap), _audioVizPanel.Height - 4f - bh, bw, bh);
            }
        };
        rightAudio.Controls.Add(_audioVizPanel);

        _btnMusicToggle = UiFactory.MakeButton(DakhlaI18n.T("hdr.music_play"), SahrawiPalette.Amber, Color.White, 0, 32);
        _btnMusicToggle.Font = UiFactory.GetFont("Segoe UI", 8.8f, FontStyle.Bold);
        _btnMusicToggle.Padding = new Padding(11, 4, 11, 4);
        _btnMusicToggle.Margin = new Padding(0, 2, 6, 2);
        _btnMusicToggle.Click += (_, _) =>
        {
            _audio.ToggleMusic();
            SyncMusicBar();
            ShowToast(DakhlaI18n.T(_audio.IsMusicPlaying ? "hdr.music_on_toast" : "hdr.music_off_toast"));
        };
        rightAudio.Controls.Add(_btnMusicToggle);

        foreach (var (m, key) in new[]
                 {
                     (SoundscapeMode.Azawan, "hdr.mode_azawan"),
                     (SoundscapeMode.Tidinit, "hdr.mode_tidinit"),
                     (SoundscapeMode.Waves, "hdr.mode_waves")
                 })
        {
            var mb = UiFactory.MakeButton(DakhlaI18n.T(key), SahrawiPalette.IndigoMid, Color.White, 0, 30);
            mb.Font = UiFactory.GetFont("Segoe UI", 8.3f, FontStyle.Bold);
            mb.Padding = new Padding(9, 4, 9, 4);
            mb.Margin = new Padding(0, 3, 4, 2);
            mb.Tag = key;
            var modeCopy = m;
            mb.Click += (_, _) =>
            {
                _audio.SetMode(modeCopy);
                if (!_audio.IsMusicPlaying) _audio.StartMusic();
                SyncMusicBar();
            };
            _modeButtons[m] = mb;
            rightAudio.Controls.Add(mb);
        }

        _volSlider = new TrackBar
        {
            Width = 76,
            Height = 30,
            Minimum = 10,
            Maximum = 100,
            Value = _audio.VolumePercent,
            TickStyle = TickStyle.None,
            BackColor = SahrawiPalette.Indigo,
            Margin = new Padding(4, 4, 8, 0)
        };
        _volSlider.Scroll += (_, _) => _audio.SetVolumePercent(_volSlider.Value);
        rightAudio.Controls.Add(_volSlider);

        foreach (var (lang, lbl) in new[]
                 {
                     (AppLanguage.Fr, "FR"),
                     (AppLanguage.Ar, "عربي"),
                     (AppLanguage.En, "EN")
                 })
        {
            var lb = UiFactory.MakeButton(lbl, SahrawiPalette.IndigoDeep, Color.White, 0, 30);
            lb.Font = UiFactory.GetFont("Segoe UI", 8.2f, FontStyle.Bold);
            lb.Padding = new Padding(8, 3, 8, 3);
            lb.Margin = new Padding(0, 3, 4, 2);
            var langCopy = lang;
            lb.Click += (_, _) => ChangeLanguage(langCopy);
            _langButtons[lang] = lb;
            rightAudio.Controls.Add(lb);
        }

        _btnQuickSave = UiFactory.MakeButton(DakhlaI18n.T("hdr.save_json"), SahrawiPalette.Lagoon, Color.White, 0, 32);
        _btnQuickSave.Font = UiFactory.GetFont("Segoe UI", 8.6f, FontStyle.Bold);
        _btnQuickSave.Padding = new Padding(10, 4, 10, 4);
        _btnQuickSave.Margin = new Padding(4, 2, 0, 2);
        _btnQuickSave.Click += (_, _) =>
        {
            DakhlaStateEngine.SaveProgress(_state, DakhlaStateEngine.DefaultSavePath);
            _audio.PlayGentleChime();
            ShowToast(DakhlaI18n.T("hdr.saved_toast"));
        };
        rightAudio.Controls.Add(_btnQuickSave);

        headerLayout.Controls.Add(rightAudio, 1, 0);
        _headerBar.Controls.Add(headerLayout);
        _headerBar.Controls.Add(topStrip);

        // 2. Barre latérale gauche Indigo Sahraoui (navigation verticale moderne)
        _sidebar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 242,
            BackColor = SahrawiPalette.IndigoDeep
        };
        _sidebar.Paint += (_, e) =>
        {
            using var p = new Pen(Color.FromArgb(30, 58, 95), 1.5f);
            e.Graphics.DrawLine(p, _sidebar.Width - 1, 0, _sidebar.Width - 1, _sidebar.Height);
        };

        // Carte marque + avatar explorateur + emblème Hassani en haut de la sidebar (clic -> Profil)
        _sidebarProfileCard = new DoubleBufferedPanel
        {
            Dock = DockStyle.Top,
            Height = 84,
            BackColor = SahrawiPalette.IndigoDeep,
            Cursor = Cursors.Hand
        };
        _sidebarProfileCard.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(SahrawiPalette.IndigoDeep);

            var box = new RectangleF(10, 10, _sidebarProfileCard.Width - 20, 64);
            using var path = SahrawiArtRenderer.CreateRoundedRect(box, 12f);
            using var bgBr = new SolidBrush(Color.FromArgb(19, 41, 75));
            using var rim = new Pen(Color.FromArgb(40, 74, 120), 1.2f);
            g.FillPath(bgBr, path);
            g.DrawPath(rim, path);

            SahrawiArtRenderer.DrawSahrawiAvatar(g, 40, 42, 20, _state.Profile?.Avatar);
            SahrawiArtRenderer.DrawHassaniBrandEmblem(g, new RectangleF(_sidebarProfileCard.Width - 40, 14, 24, 24));

            var stats = DakhlaStateEngine.ComputeStats(_state);
            string name = _state.Profile?.Pseudonyme ?? DakhlaI18n.T("sidebar.visitor");
            string rank = stats.TotalXp >= 600
                ? DakhlaI18n.T("rank.ambassador")
                : stats.TotalXp >= 250 ? DakhlaI18n.T("rank.explorer") : DakhlaI18n.T("rank.traveler");
            string sub = _state.Profile == null ? DakhlaI18n.T("sidebar.setup_profile") : $"{stats.TotalXp} XP · {rank}";

            using var wBr = new SolidBrush(Color.White);
            using var gBr = new SolidBrush(SahrawiPalette.GoldSoft);
            using var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
            g.DrawString(name, UiFactory.GetFont("Segoe UI", 10f, FontStyle.Bold), wBr, new RectangleF(68, 19, _sidebarProfileCard.Width - 112, 22), sf);
            g.DrawString(sub, UiFactory.GetFont("Segoe UI", 8.2f, FontStyle.Regular), gBr, new RectangleF(68, 42, _sidebarProfileCard.Width - 82, 20), sf);
        };
        _sidebarProfileCard.Click += (_, _) => NavigateTo("profile");

        // Zone scrollable de navigation
        var navScroll = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = SahrawiPalette.IndigoDeep,
            Padding = new Padding(0, 4, 0, 8)
        };

        var navList = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 0,
            BackColor = SahrawiPalette.IndigoDeep,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        navList.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

        void AddNavGroup(string groupKey)
        {
            var lbl = new Label
            {
                Text = DakhlaI18n.T(groupKey),
                UseMnemonic = false,
                Font = UiFactory.GetFont("Consolas", 7.6f, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 140, 185),
                BackColor = SahrawiPalette.IndigoDeep,
                AutoSize = false,
                Height = 24,
                Padding = new Padding(16, 8, 0, 0),
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 4, 0, 2)
            };
            _navGroupLabels[groupKey] = lbl;
            int r = navList.RowCount++;
            navList.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            navList.Controls.Add(lbl, 0, r);
        }

        void AddNavItem(string id, string titleKey, string? badge = null)
        {
            var item = new SidebarNavItem(id, DakhlaI18n.T(titleKey), badge) { Dock = DockStyle.Fill, Tag = titleKey };
            string idCopy = id;
            item.Click += (_, _) => NavigateTo(idCopy);
            _navItems.Add(item);
            int r = navList.RowCount++;
            navList.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            navList.Controls.Add(item, 0, r);
        }

        AddNavGroup("grp.discovery");
        AddNavItem("overview", "nav.overview");
        AddNavItem("profile", "nav.profile");
        AddNavItem("map", "nav.map");
        AddNavItem("stages", "nav.stages", "0/4");

        AddNavGroup("grp.culture");
        AddNavItem("videos", "nav.videos");
        AddNavItem("games", "nav.games", "3");
        AddNavItem("souk", "nav.souk");
        AddNavItem("planner", "nav.planner");

        AddNavGroup("grp.collection");
        AddNavItem("badges", "nav.badges", "0/12");
        AddNavItem("leaderboard", "nav.leaderboard");
        AddNavItem("passport", "nav.passport");

        navScroll.Controls.Add(navList);

        // Pied de sidebar : jauge de progression globale
        _sidebarProgressBar = new DoubleBufferedPanel
        {
            Dock = DockStyle.Bottom,
            Height = 68,
            BackColor = SahrawiPalette.IndigoDeep
        };
        _sidebarProgressBar.Paint += (_, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(SahrawiPalette.IndigoDeep);

            var stats = DakhlaStateEngine.ComputeStats(_state);
            float pct = Math.Clamp(stats.CompletionPct / 100f, 0f, 1f);

            using var sepPen = new Pen(Color.FromArgb(30, 58, 95), 1f);
            g.DrawLine(sepPen, 14, 2, _sidebarProgressBar.Width - 14, 2);

            using var lblBr = new SolidBrush(Color.FromArgb(148, 163, 184));
            using var valBr = new SolidBrush(SahrawiPalette.GoldSoft);
            g.DrawString(DakhlaI18n.T("sidebar.progress"), UiFactory.GetFont("Consolas", 7.4f, FontStyle.Bold), lblBr, 14, 12);
            g.DrawString($"{stats.CompletionPct}%", UiFactory.GetFont("Consolas", 8.2f, FontStyle.Bold), valBr, _sidebarProgressBar.Width - 46, 11);

            var track = new RectangleF(14, 32, _sidebarProgressBar.Width - 28, 8);
            using var tPath = SahrawiArtRenderer.CreateRoundedRect(track, 4f);
            using var tBr = new SolidBrush(Color.FromArgb(24, 52, 88));
            g.FillPath(tBr, tPath);

            if (pct > 0.01f)
            {
                float fw = Math.Max(8f, track.Width * pct);
                var fill = new RectangleF(14, 32, fw, 8);
                using var fPath = SahrawiArtRenderer.CreateRoundedRect(fill, 4f);
                using var fBr = new LinearGradientBrush(fill, SahrawiPalette.Lagoon, SahrawiPalette.Gold, 0f);
                g.FillPath(fBr, fPath);
            }

            g.DrawString("23°43'N · 15°56'W · Rio de Oro", UiFactory.GetFont("Consolas", 7.2f, FontStyle.Regular), lblBr, 14, 46);
        };

        _sidebar.Controls.Add(navScroll);
        _sidebar.Controls.Add(_sidebarProgressBar);
        _sidebar.Controls.Add(_sidebarProfileCard);

        // 3. Conteneur principal des vues + Toast
        _contentHost = new Panel { Dock = DockStyle.Fill, BackColor = SahrawiPalette.SandBg };
        _toastBanner = new Label
        {
            Visible = false,
            AutoSize = false,
            Dock = DockStyle.Bottom,
            Height = 34,
            BackColor = SahrawiPalette.Emerald,
            ForeColor = Color.White,
            UseMnemonic = false,
            Font = UiFactory.GetFont("Segoe UI", 9.5f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };

        Controls.Add(_contentHost);
        Controls.Add(_toastBanner);
        Controls.Add(_sidebar);
        Controls.Add(_headerBar);

        SyncHeader();
        SyncMusicBar();
        SyncLanguageBar();
    }

    private void NavigateTo(string viewId)
    {
        _activeView = viewId;
        _videoView?.SetActive(viewId == "videos");
        if (viewId != "games" && viewId != "instrument") _gamesView?.StopAllLoops();

        foreach (var item in _navItems)
        {
            item.Active = item.NavId == viewId || (viewId == "instrument" && item.NavId == "games");
        }
        _lblTopSectionTitle.Text = DakhlaI18n.T("page." + viewId);

        Control target = GetOrCreateView(viewId);

        _contentHost.SuspendLayout();
        foreach (Control c in _contentHost.Controls)
        {
            if (c != target && c.Visible) c.Visible = false;
        }
        if (!_contentHost.Controls.Contains(target))
        {
            target.Dock = DockStyle.Fill;
            _contentHost.Controls.Add(target);
        }
        target.Visible = true;
        target.BringToFront();
        _contentHost.ResumeLayout(true);

        if (viewId == "videos") _videoView?.SetActive(true);
    }

    private Control GetOrCreateView(string viewId)
    {
        bool dirty = _dirtyViews.Remove(viewId);

        switch (viewId)
        {
            case "overview":
                if (_overviewView == null)
                {
                    _overviewView = new OverviewView(
                        _state, _audio,
                        NavigateTo,
                        stageId => { _state.ActiveStageId = stageId; MarkDirty("stages"); NavigateTo("stages"); },
                        videoId => { NavigateTo("videos"); _videoView?.OpenVideo(videoId); });
                }
                else if (dirty) _overviewView.Rebuild();
                return _overviewView;

            case "profile":
                if (_profileView == null)
                    _profileView = new ProfileView(_state, _audio, () => OnProgressChanged("profile"), ShowToast);
                else if (dirty) _profileView.Rebuild();
                return _profileView;

            case "map":
                if (_mapView == null)
                    _mapView = new PeninsulaMapView(
                        _state, _audio,
                        stageId => { _state.ActiveStageId = stageId; MarkDirty("stages"); NavigateTo("stages"); },
                        () => OnProgressChanged("map"),
                        ShowToast);
                else if (dirty) _mapView.Rebuild();
                return _mapView;

            case "stages":
                if (_stagesView == null)
                    _stagesView = new StagesView(_state, _audio, () => OnProgressChanged("stages"), ShowToast);
                else if (dirty) _stagesView.Rebuild();
                return _stagesView;

            case "videos":
                if (_videoView == null)
                    _videoView = new VideoStudioView(_audio, _state, SyncMusicBar);
                else if (dirty) _videoView.BuildLayout();
                return _videoView;

            case "games":
                if (_gamesView == null)
                    _gamesView = new GamesHubView(_state, _audio, () => OnProgressChanged("games"), ShowToast);
                else
                {
                    if (dirty) _gamesView.Rebuild();
                    else _gamesView.ShowGame("hub");
                }
                return _gamesView;

            case "instrument":
                if (_gamesView == null)
                    _gamesView = new GamesHubView(_state, _audio, () => OnProgressChanged("games"), ShowToast);
                else if (dirty) _gamesView.Rebuild();
                _gamesView.ShowGame("tidinit");
                return _gamesView;

            case "souk":
                if (_soukView == null)
                    _soukView = new SoukAndHassaniView(
                        _state, _audio, () => OnProgressChanged("souk"),
                        stageId => { _state.ActiveStageId = stageId; MarkDirty("stages"); NavigateTo("stages"); },
                        () => NavigateTo("games"),
                        ShowToast);
                else if (dirty) _soukView.Rebuild();
                return _soukView;

            case "planner":
                if (_plannerView == null)
                    _plannerView = new PlannerView(_state, _audio, () => NavigateTo("map"), () => NavigateTo("passport"), ShowToast);
                else if (dirty) _plannerView.Rebuild();
                return _plannerView;

            case "badges":
                if (_badgesView == null)
                    _badgesView = new PassportAndCommunityView(_state, _audio, () => OnProgressChanged("badges"), ShowToast, "badges");
                else if (dirty) _badgesView.Rebuild();
                return _badgesView;

            case "leaderboard":
                if (_leaderboardView == null)
                    _leaderboardView = new PassportAndCommunityView(_state, _audio, () => OnProgressChanged("leaderboard"), ShowToast, "leaderboard");
                else if (dirty) _leaderboardView.Rebuild();
                return _leaderboardView;

            case "passport":
                if (_passportView == null)
                    _passportView = new PassportAndCommunityView(_state, _audio, () => OnProgressChanged("passport"), ShowToast, "passport");
                else if (dirty) _passportView.Rebuild();
                return _passportView;

            default:
                return GetOrCreateView("overview");
        }
    }

    private void ChangeLanguage(AppLanguage lang)
    {
        if (_state.Language == lang) return;
        _state.Language = lang;
        DakhlaI18n.Current = lang;
        Text = DakhlaI18n.T("app.window_title");

        foreach (var (key, lbl) in _navGroupLabels) lbl.Text = DakhlaI18n.T(key);
        foreach (var item in _navItems)
        {
            if (item.Tag is string k) item.Title = DakhlaI18n.T(k);
        }

        foreach (var id in new[] { "overview", "profile", "map", "stages", "videos", "games", "instrument", "souk", "planner", "badges", "leaderboard", "passport" })
        {
            _dirtyViews.Add(id);
        }

        SyncHeader();
        SyncMusicBar();
        SyncLanguageBar();
        NavigateTo(_activeView);

        _audio.PlayGentleChime();
        ShowToast(DakhlaI18n.T("hdr.lang_toast"));
        try { DakhlaStateEngine.SaveProgress(_state, DakhlaStateEngine.DefaultSavePath); }
        catch { /* Ignorer */ }
    }

    private void SyncLanguageBar()
    {
        foreach (var (lang, btn) in _langButtons)
        {
            bool act = _state.Language == lang;
            btn.BackColor = act ? SahrawiPalette.Gold : SahrawiPalette.IndigoDeep;
            btn.ForeColor = act ? SahrawiPalette.Indigo : Color.White;
        }
    }

    private void MarkDirty(string viewId) => _dirtyViews.Add(viewId);

    private void OnProgressChanged(string? sourceView = null)
    {
        foreach (var id in new[] { "overview", "profile", "map", "stages", "souk", "planner", "badges", "leaderboard", "passport" })
        {
            if (id != sourceView) _dirtyViews.Add(id);
        }
        SyncHeader();
        try { DakhlaStateEngine.SaveProgress(_state, DakhlaStateEngine.DefaultSavePath); }
        catch { /* Ignorer erreur disque éventuelle */ }
        CheckNewBadges();
    }

    private void CheckNewBadges()
    {
        var codes = DakhlaStateEngine.ComputeStats(_state).UnlockedBadgeCodes;
        foreach (var code in codes)
        {
            if (!_knownBadges.Add(code)) continue;
            var def = DakhlaContentCatalog.Badges.FirstOrDefault(b => b.Code == code);
            if (def != null) _celebrations.Enqueue(def);
        }
        if (_celebrations.Count > 0 && !_celebrating && IsHandleCreated)
            BeginInvoke(new Action(ShowNextCelebration));
    }

    private void ShowNextCelebration()
    {
        if (_celebrating || _celebrations.Count == 0 || IsDisposed) return;
        _celebrating = true;
        var def = _celebrations.Dequeue();
        var stats = DakhlaStateEngine.ComputeStats(_state);
        DialogResult result;
        try
        {
            _audio.PlayVictoryFanfare();
            using var dlg = new BadgeCelebrationForm(def, stats.UnlockedBadgeCodes.Count, stats.TotalBadgesCount,
                RectangleToScreen(ClientRectangle));
            result = dlg.ShowDialog(this);
        }
        finally
        {
            _celebrating = false;
        }

        if (result == DialogResult.Yes)
        {
            _celebrations.Clear();
            NavigateTo("badges");
        }
        else if (_celebrations.Count > 0)
        {
            BeginInvoke(new Action(ShowNextCelebration));
        }
    }

    private void SyncHeader()
    {
        var stats = DakhlaStateEngine.ComputeStats(_state);
        string who = _state.Profile?.Pseudonyme ?? DakhlaI18n.T("sidebar.visitor");
        _lblStatsBadge.Text = $"{who}  ·  {stats.CompletedCount}/{stats.TotalStages} {DakhlaI18n.T("stats.quests")}  ·  {stats.UnlockedBadgeCodes.Count}/12 {DakhlaI18n.T("stats.badges")}  ·  {stats.TotalXp} XP";
        _lblTopSectionTitle.Text = DakhlaI18n.T("page." + _activeView);
        _btnQuickSave.Text = DakhlaI18n.T("hdr.save_json");

        foreach (var item in _navItems)
        {
            if (item.NavId == "stages") item.BadgeText = $"{stats.CompletedCount}/{stats.TotalStages}";
            else if (item.NavId == "badges") item.BadgeText = $"{stats.UnlockedBadgeCodes.Count}/12";
        }
        _sidebarProfileCard?.Invalidate();
        _sidebarProgressBar?.Invalidate();
    }

    private void SyncMusicBar()
    {
        _btnMusicToggle.Text = DakhlaI18n.T(_audio.IsMusicPlaying ? "hdr.music_active" : "hdr.music_play");
        _btnMusicToggle.BackColor = _audio.IsMusicPlaying ? SahrawiPalette.Emerald : SahrawiPalette.Amber;
        foreach (var (m, mb) in _modeButtons)
        {
            if (mb.Tag is string key) mb.Text = DakhlaI18n.T(key);
            bool act = _audio.IsMusicPlaying && _audio.CurrentMode == m;
            mb.BackColor = act ? SahrawiPalette.Gold : SahrawiPalette.IndigoMid;
            mb.ForeColor = act ? SahrawiPalette.Indigo : Color.White;
        }
    }

    private void ShowToast(string msg)
    {
        _toastBanner.Text = "✓  " + msg;
        _toastBanner.Visible = true;
        _toastTimer.Stop();
        _toastTimer.Start();
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (ActiveControl is not TextBoxBase and not ComboBox &&
            (_activeView == "games" || _activeView == "instrument") &&
            _gamesView != null &&
            _gamesView.HandleKeyDown(keyData & Keys.KeyCode))
        {
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        _gamesView?.HandleKeyUp(e.KeyCode);
        base.OnKeyUp(e);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _headerAnimTimer.Stop();
        _headerAnimTimer.Dispose();
        _toastTimer.Stop();
        _toastTimer.Dispose();
        _videoView?.SetActive(false);
        _gamesView?.StopAllLoops();
        _audio.StopVoice();
        _audio.Dispose();
        try { DakhlaStateEngine.SaveProgress(_state, DakhlaStateEngine.DefaultSavePath); }
        catch { /* Ignorer */ }
        base.OnFormClosing(e);
    }
}
