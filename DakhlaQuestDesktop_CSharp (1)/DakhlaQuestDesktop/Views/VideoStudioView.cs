using DakhlaQuest.Audio;
using DakhlaQuest.Graphics;
using DakhlaQuest.Models;
using DakhlaQuest.Services;

namespace DakhlaQuest.Views;

public sealed class VideoStudioView : ScrollablePagePanel
{
    private readonly HassaniAudioEngine _audio;
    private readonly DakhlaProgressState _state;
    private readonly Action _onMusicStateChanged;

    private DakhlaDocumentaryVideo _activeVideo = DakhlaContentCatalog.DocumentaryVideos[0];
    private readonly List<DocParticle> _particles = new();
    private readonly System.Windows.Forms.Timer _frameTimer;
    private double _currentTimeSec;
    private double _globalSec;
    private bool _isPlaying = true;
    private bool _updatingSeekBar;

    private DoubleBufferedPanel _viewport = null!;
    private TrackBar _seekBar = null!;
    private Label _lblTime = null!;
    private Button _btnPlayPause = null!;
    private FlowLayoutPanel _sceneBtns = null!;

    public VideoStudioView(HassaniAudioEngine audio, DakhlaProgressState state, Action onMusicStateChanged)
    {
        _audio = audio;
        _state = state;
        _onMusicStateChanged = onMusicStateChanged;

        _frameTimer = new System.Windows.Forms.Timer { Interval = 33 };
        _frameTimer.Tick += OnFrameTick;

        InitParticles(_activeVideo.Atmosphere);
        BuildLayout();
    }

    public void OpenVideo(string videoId)
    {
        var found = DakhlaContentCatalog.DocumentaryVideos.FirstOrDefault(v => v.Id == videoId);
        if (found != null)
        {
            SelectVideo(found, autoStartAudio: true);
        }
        SetActive(true);
    }

    public void SetActive(bool active)
    {
        if (active) _frameTimer.Start();
        else _frameTimer.Stop();
    }

    private void InitParticles(VideoAtmosphere atmo)
    {
        _particles.Clear();
        var rng = new Random(17);
        int count = atmo == VideoAtmosphere.TeaSteam ? 26 : 36;
        for (int i = 0; i < count; i++)
        {
            _particles.Add(new DocParticle
            {
                X = (float)rng.NextDouble(),
                Y = (float)rng.NextDouble(),
                Vx = atmo is VideoAtmosphere.DuneWind or VideoAtmosphere.KitesWater
                    ? 0.025f + (float)rng.NextDouble() * 0.045f
                    : ((float)rng.NextDouble() - 0.5f) * 0.012f,
                Vy = atmo == VideoAtmosphere.TeaSteam
                    ? -(0.025f + (float)rng.NextDouble() * 0.03f)
                    : ((float)rng.NextDouble() - 0.5f) * 0.012f,
                Size = atmo == VideoAtmosphere.TeaSteam ? 14f + (float)rng.NextDouble() * 20f : 2.2f + (float)rng.NextDouble() * 2.5f,
                Alpha = 0.25f + (float)rng.NextDouble() * 0.45f,
                Phase = (float)(rng.NextDouble() * Math.PI * 2.0)
            });
        }
    }

    private (int Index, VideoScene Scene, float LocalTime) GetSceneSnapshot()
    {
        float acc = 0f;
        for (int i = 0; i < _activeVideo.Scenes.Count; i++)
        {
            var sc = _activeVideo.Scenes[i];
            if (_currentTimeSec < acc + sc.DurationSec || i == _activeVideo.Scenes.Count - 1)
            {
                return (i, sc, Math.Max(0f, (float)_currentTimeSec - acc));
            }
            acc += sc.DurationSec;
        }
        return (0, _activeVideo.Scenes[0], 0f);
    }

    public void BuildLayout()
    {
        ClearSections();

        var header = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 20, 14);
        var hdrGrid = UiFactory.MakeGrid(50f, 50f);

        var hdrLeft = new BorderedCard(Color.White, Color.White, 0, 0) { Margin = new Padding(0) };
        hdrLeft.AddRow(UiFactory.MakeText(DakhlaI18n.T("vid.eye"), 9f, FontStyle.Bold, SahrawiPalette.Amber), 2);
        hdrLeft.AddRow(UiFactory.MakeText(DakhlaI18n.T("vid.title"), 14.5f, FontStyle.Bold, SahrawiPalette.Indigo), 0);

        var hdrBtns = UiFactory.MakeFlowRow(0);
        hdrBtns.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        foreach (var (mode, lblKey) in new[]
                 {
                     (SoundscapeMode.Azawan, "hdr.mode_azawan"),
                     (SoundscapeMode.Tidinit, "hdr.mode_tidinit"),
                     (SoundscapeMode.Waves, "hdr.mode_waves")
                 })
        {
            bool cur = _audio.CurrentMode == mode && _audio.IsMusicPlaying;
            var btn = UiFactory.MakeButton(DakhlaI18n.T(lblKey), cur ? SahrawiPalette.Indigo : SahrawiPalette.SandSoft,
                cur ? Color.White : SahrawiPalette.Indigo, 0, 32);
            var modeCopy = mode;
            btn.Click += (_, _) =>
            {
                _audio.SetMode(modeCopy);
                if (!_audio.IsMusicPlaying) _audio.StartMusic();
                _onMusicStateChanged();
                BuildLayout();
            };
            hdrBtns.Controls.Add(btn);
        }

        var btnMusicToggle = UiFactory.MakeButton(
            DakhlaI18n.T(_audio.IsMusicPlaying ? "hdr.music_active" : "hdr.music_play"),
            _audio.IsMusicPlaying ? SahrawiPalette.Amber : Color.White,
            _audio.IsMusicPlaying ? Color.White : SahrawiPalette.Indigo, 0, 32);
        btnMusicToggle.Click += (_, _) =>
        {
            _audio.ToggleMusic();
            _onMusicStateChanged();
            BuildLayout();
        };
        hdrBtns.Controls.Add(btnMusicToggle);

        UiFactory.AddGridCell(hdrGrid, hdrLeft, 0, 0, 12);
        UiFactory.AddGridCell(hdrGrid, hdrBtns, 1, 0, 0);
        header.AddRow(hdrGrid, 0);
        AddSection(header, 14);

        var bodyGrid = UiFactory.MakeGrid(64f, 36f);

        var playerCard = UiFactory.MakeGridCard(SahrawiPalette.Indigo, SahrawiPalette.IndigoDeep, 16);
        _viewport = new DoubleBufferedPanel
        {
            Height = 400,
            Dock = DockStyle.Top,
            BackColor = SahrawiPalette.IndigoDeep
        };
        _viewport.Paint += (_, e) =>
        {
            var snap = GetSceneSnapshot();
            float p = Math.Clamp(snap.LocalTime / snap.Scene.DurationSec, 0f, 1f);
            SahrawiArtRenderer.RenderDocumentaryFrame(
                e.Graphics,
                new RectangleF(0, 0, _viewport.Width, _viewport.Height),
                _activeVideo,
                snap.Scene,
                p,
                _globalSec,
                _particles,
                showOverlayText: true);
        };
        playerCard.AddRow(_viewport, 10);

        _seekBar = new TrackBar
        {
            Dock = DockStyle.Top,
            Height = 28,
            Minimum = 0,
            Maximum = (int)Math.Round(_activeVideo.TotalDurationSec * 10),
            TickStyle = TickStyle.None,
            BackColor = SahrawiPalette.Indigo
        };
        _seekBar.ValueChanged += (_, _) =>
        {
            if (_updatingSeekBar) return;
            _currentTimeSec = _seekBar.Value / 10.0;
            _viewport.Invalidate();
            UpdateTimeAndSceneLabels();
        };
        playerCard.AddRow(_seekBar, 8);

        var scRowGrid = UiFactory.MakeGrid(76f, 24f);
        _sceneBtns = UiFactory.MakeFlowRow(0);
        float offset = 0f;
        for (int i = 0; i < _activeVideo.Scenes.Count; i++)
        {
            var sc = _activeVideo.Scenes[i];
            float targetSec = offset;
            var sb = UiFactory.MakeButton($"0{i + 1}. {sc.HassaniCue.Split('·')[0].Trim()}", SahrawiPalette.IndigoMid, Color.White, 0, 28);
            sb.Font = new Font("Segoe UI", 8.2f, FontStyle.Bold);
            sb.Padding = new Padding(8, 3, 8, 3);
            sb.Tag = i;
            sb.Click += (_, _) =>
            {
                _currentTimeSec = targetSec;
                SyncSeekBar();
                _viewport.Invalidate();
            };
            _sceneBtns.Controls.Add(sb);
            offset += sc.DurationSec;
        }
        _lblTime = UiFactory.MakeMonoText($"00:00 / {_activeVideo.DurationLabel}", 9f, FontStyle.Bold, SahrawiPalette.GoldSoft);
        _lblTime.Anchor = AnchorStyles.Right;
        UiFactory.AddGridCell(scRowGrid, _sceneBtns, 0, 0, 8);
        UiFactory.AddGridCell(scRowGrid, _lblTime, 1, 0, 0);
        playerCard.AddRow(scRowGrid, 10);

        var ctrlFlow = UiFactory.MakeFlowRow(0);
        _btnPlayPause = UiFactory.MakeButton(DakhlaI18n.T(_isPlaying ? "vid.pause" : "vid.play"), SahrawiPalette.Amber, Color.White, 0, 34);
        _btnPlayPause.Click += (_, _) =>
        {
            _isPlaying = !_isPlaying;
            _btnPlayPause.Text = DakhlaI18n.T(_isPlaying ? "vid.pause" : "vid.play");
            if (_isPlaying && !_audio.IsMusicPlaying)
            {
                _audio.StartMusic();
                _onMusicStateChanged();
            }
        };
        ctrlFlow.Controls.Add(_btnPlayPause);

        var btnRestart = UiFactory.MakeButton(DakhlaI18n.T("vid.replay"), SahrawiPalette.IndigoMid, Color.White, 0, 34);
        btnRestart.Click += (_, _) =>
        {
            _currentTimeSec = 0;
            _isPlaying = true;
            _btnPlayPause.Text = DakhlaI18n.T("vid.pause");
            SyncSeekBar();
            _viewport.Invalidate();
        };
        ctrlFlow.Controls.Add(btnRestart);

        var btnVoice = UiFactory.MakeButton(DakhlaI18n.T("vid.voice_btn"), SahrawiPalette.Lagoon, Color.White, 0, 34);
        btnVoice.Click += (_, _) =>
        {
            var snapNow = GetSceneSnapshot();
            _audio.SpeakHassaniCue(snapNow.Scene.HassaniCue, snapNow.Scene.HassaniMeaning, _state.Language);
        };
        ctrlFlow.Controls.Add(btnVoice);

        var noteLbl = UiFactory.MakeInlineLabel("♪ " + _activeVideo.MusicalNote, 8.8f, FontStyle.Regular, Color.FromArgb(203, 213, 225));
        noteLbl.Margin = new Padding(8, 8, 0, 0);
        ctrlFlow.Controls.Add(noteLbl);
        playerCard.AddRow(ctrlFlow, 0);

        var playlistPanel = UiFactory.MakeGridCard(Color.White, SahrawiPalette.BorderSand, 16);
        playlistPanel.AddRow(new SahrawiMotifStrip(darkTone: false), 8);
        playlistPanel.AddRow(UiFactory.MakeText(DakhlaI18n.T("vid.playlist", DakhlaContentCatalog.DocumentaryVideos.Count),
            11f, FontStyle.Bold, SahrawiPalette.Indigo), 10);

        foreach (var vid in DakhlaContentCatalog.DocumentaryVideos)
        {
            bool sel = vid.Id == _activeVideo.Id;
            var row = new BorderedCard(sel ? SahrawiPalette.SandBg : Color.White, sel ? SahrawiPalette.Amber : SahrawiPalette.BorderSand, 10, 10)
            {
                Cursor = Cursors.Hand
            };
            var rGrid = UiFactory.MakeGrid(26f, 74f);
            string pKey = SahrawiArtRenderer.ResolveVideoPosterKey(vid.Id);
            var pThumb = new DoubleBufferedPanel { Height = 58, MinimumSize = new Size(64, 58), BackColor = SahrawiPalette.IndigoDeep, Cursor = Cursors.Hand };
            pThumb.Paint += (_, e) =>
            {
                if (pThumb.Width < 4 || pThumb.Height < 4) return;
                var rect = new RectangleF(0, 0, pThumb.Width, pThumb.Height);
                if (!SahrawiArtRenderer.DrawPhotoCover(e.Graphics, rect, pKey, zoom: 1.03f, highQuality: true))
                    SahrawiArtRenderer.RenderDocumentaryFrame(e.Graphics, rect, vid, vid.Scenes[0], 0.5f, 0, Array.Empty<DocParticle>(), showOverlayText: false);
            };
            var rTxt = new BorderedCard(sel ? SahrawiPalette.SandBg : Color.White, sel ? SahrawiPalette.SandBg : Color.White, 0, 0) { Margin = new Padding(0), Cursor = Cursors.Hand };
            rTxt.AddRow(UiFactory.MakeMonoText($"{DakhlaI18n.VideoCategory(vid)} · {vid.DurationLabel}", 8.2f, FontStyle.Bold, SahrawiPalette.Amber), 2);
            rTxt.AddRow(UiFactory.MakeText(DakhlaI18n.VideoTitle(vid), 9.5f, FontStyle.Bold, SahrawiPalette.Indigo), 2);
            rTxt.AddRow(UiFactory.MakeText(vid.Description, 8.2f, FontStyle.Regular, SahrawiPalette.SlateText), 0);

            UiFactory.AddGridCell(rGrid, pThumb, 0, 0, 10);
            UiFactory.AddGridCell(rGrid, rTxt, 1, 0, 0);
            row.AddRow(rGrid, 0);

            var vidCopy = vid;
            void OnPick(object? s, EventArgs e) => SelectVideo(vidCopy, autoStartAudio: true);
            row.Click += OnPick;
            pThumb.Click += OnPick;
            rTxt.Click += OnPick;
            foreach (Control ch in rTxt.Controls) ch.Click += OnPick;
            playlistPanel.AddRow(row, 8);
        }

        UiFactory.AddGridCell(bodyGrid, playerCard, 0, 0, 16);
        UiFactory.AddGridCell(bodyGrid, playlistPanel, 1, 0, 0);
        AddSection(bodyGrid, 0);

        UpdateTimeAndSceneLabels();
        FinishLayout(resetScroll: true);
    }

    private void SelectVideo(DakhlaDocumentaryVideo video, bool autoStartAudio)
    {
        _activeVideo = video;
        _currentTimeSec = 0;
        _isPlaying = true;
        InitParticles(video.Atmosphere);
        if (autoStartAudio)
        {
            _audio.SetMode(video.RecommendedSound);
            if (!_audio.IsMusicPlaying) _audio.StartMusic();
            _onMusicStateChanged();
        }
        BuildLayout();
    }

    private void OnFrameTick(object? sender, EventArgs e)
    {
        const float dt = 0.033f;
        _globalSec += dt;

        if (_isPlaying)
        {
            _currentTimeSec += dt;
            if (_currentTimeSec >= _activeVideo.TotalDurationSec)
            {
                _currentTimeSec = 0;
            }
            foreach (var pt in _particles)
            {
                pt.X += pt.Vx * dt;
                pt.Y += pt.Vy * dt;
                if (pt.X > 1.05f) pt.X = -0.05f;
                if (pt.X < -0.05f) pt.X = 1.05f;
                if (pt.Y < -0.08f) pt.Y = 1.05f;
                if (pt.Y > 1.05f) pt.Y = -0.05f;
            }
            SyncSeekBar();
            UpdateTimeAndSceneLabels();
        }

        _viewport?.Invalidate();
    }

    private void SyncSeekBar()
    {
        if (_seekBar == null) return;
        _updatingSeekBar = true;
        int val = Math.Clamp((int)Math.Round(_currentTimeSec * 10), _seekBar.Minimum, _seekBar.Maximum);
        _seekBar.Value = val;
        _updatingSeekBar = false;
    }

    private void UpdateTimeAndSceneLabels()
    {
        if (_lblTime == null) return;
        int sec = Math.Max(0, (int)Math.Floor(_currentTimeSec));
        _lblTime.Text = $"{sec / 60:00}:{sec % 60:00} / {_activeVideo.DurationLabel}";
        var snap = GetSceneSnapshot();
        foreach (Control c in _sceneBtns.Controls)
        {
            if (c is Button b && b.Tag is int idx)
            {
                b.BackColor = idx == snap.Index ? SahrawiPalette.Gold : SahrawiPalette.IndigoMid;
                b.ForeColor = idx == snap.Index ? SahrawiPalette.Indigo : Color.White;
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _frameTimer.Stop();
            _frameTimer.Dispose();
        }
        base.Dispose(disposing);
    }
}
