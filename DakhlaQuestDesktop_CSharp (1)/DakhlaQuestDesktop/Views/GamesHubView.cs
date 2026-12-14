using System.Drawing.Drawing2D;
using DakhlaQuest.Audio;
using DakhlaQuest.Graphics;
using DakhlaQuest.Models;
using DakhlaQuest.Services;

namespace DakhlaQuest.Views;

public sealed class GamesHubView : ScrollablePagePanel
{
    private sealed record LandmarkDef(
        string Id, int Order, string Name, string Zone, string Gps,
        float X, float Y, float Radius, string Hassani, string Fact,
        string BonusQ, string[] Options, int CorrectIndex);

    private sealed class PearlObj
    {
        public float X { get; init; }
        public float Y { get; init; }
        public float Phase { get; init; }
        public bool Collected { get; set; }
    }

    private sealed record SandbarDef(float X, float Y, float Rx, float Ry, float Angle, string Label);

    private sealed class BurstParticle
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Vx { get; set; }
        public float Vy { get; set; }
        public float Life { get; set; }
        public float MaxLife { get; init; }
        public float Size { get; init; }
        public Color Col { get; init; }
    }

    private sealed record RecordedHit(bool IsTidinit, string Id, double DelayMs);

    private static readonly LandmarkDef[] Landmarks =
    {
        new("lm-pk25", 1, "PK25 · Base des Alizés", "Nord-Est de la Lagune", "23°47′N 15°55′W", 685, 165, 38,
            "« Marhaba bikoum fi Dakhla » — Soyez les bienvenus !",
            "Secteur emblématique du kitesurf : ses eaux plates et alizés constants (>250 j/an) protègent les débutants.",
            "Pourquoi ce secteur reste-t-il calme malgré le vent ?",
            new[] { "La presqu’île bloque la houle de l’océan Atlantique", "Des digues artificielles ferment la baie" }, 0),
        new("lm-dune", 2, "La Dune Blanche", "Lagon Est", "23°49′N 15°50′W", 925, 235, 40,
            "« El-Bahr ou es-Sahara » — La mer et le désert réunis.",
            "Cette dune barkhane de sable clair plonge dans les eaux émeraude et forme un lagon naturel à marée haute.",
            "Quel réflexe éco-responsable adopter sur la Dune Blanche ?",
            new[] { "Y accéder à pied sans véhicule motorisé", "Monter au sommet en quad" }, 0),
        new("lm-dragon", 3, "Île du Dragon (Herné)", "Centre de la Baie", "23°44′N 15°53′W", 660, 385, 36,
            "« Labass ? » — Tout va bien pour cette traversée ?",
            "Îlot rocheux au cœur de la lagune, accessible à pied uniquement à marée basse.",
            "À quel moment rejoindre l’Île du Dragon à pied ?",
            new[] { "Uniquement à marée basse en vérifiant les horaires", "À toute heure de la journée" }, 0),
        new("lm-ramsar", 4, "Vasières Ramsar", "Sanctuaire Ornithologique", "23°41′N 15°54′W", 785, 565, 40,
            "« Choukran » — Merci de préserver cette nature calme.",
            "Classée Zone Humide Ramsar depuis 2005, cette baie nourrit flamants roses et courlis migrateurs.",
            "Quel phénomène nourrit abondamment cette zone marine ?",
            new[] { "L’upwelling canarien (eaux froides nutritives)", "Des sources tropicales douces" }, 0),
        new("lm-khaima", 5, "Khaïma & Cité Historique", "Rive de la Presqu’île", "23°42′N 15°56′W", 415, 525, 38,
            "« Atay taht el-Khaïma » — Le thé sous la tente.",
            "Point d’accueil culturel où l’on partage l’hospitalité hassanie et le rituel des 3 verres de thé.",
            "Combien de verres composent le cérémonial du thé ?",
            new[] { "Trois verres (de l’amer au suave)", "Un seul verre servi à la hâte" }, 0)
    };

    private static readonly SandbarDef[] Sandbars =
    {
        new(745, 280, 48, 22, -0.35f, "Banc de sable Nord"),
        new(575, 420, 44, 18, 0.42f, "Haut-fond Central"),
        new(710, 455, 52, 20, -0.22f, "Courant de marée")
    };

    private static readonly (float X, float Y)[] InitialPearls =
    {
        (560, 240), (615, 195), (785, 185), (865, 295), (790, 365),
        (565, 345), (590, 465), (705, 495), (625, 585), (495, 560)
    };

    private readonly DakhlaProgressState _state;
    private readonly HassaniAudioEngine _audio;
    private readonly Action _onProgressChanged;
    private readonly Action<string> _notify;

    private string _activeTab = "hub"; // hub | explorer | chrono | tidinit

    // --- State Jeu 1: Explorer 2D ---
    private readonly System.Windows.Forms.Timer _expTimer;
    private DoubleBufferedPanel? _expCanvas;
    private Label? _expHudLbl;
    private BorderedCard? _expOverlay;
    private string _expPhase = "TITLE"; // TITLE | PLAYING | DISCOVERY | VICTORY
    private float _boatX = 520f, _boatY = 295f, _vx, _vy, _angle = -0.35f, _squash = 1f;
    private float _boostTimer, _boostCooldown, _damageFlash, _shakeMag, _elapsedTime, _waterTime;
    private PointF? _pointerTarget;
    private readonly HashSet<Keys> _heldKeys = new();
    private readonly HashSet<string> _discoveredIds = new();
    private readonly List<PearlObj> _pearls = new();
    private readonly List<BurstParticle> _bursts = new();
    private int _bonusQuizXp;
    private LandmarkDef? _activeDiscovery;
    private string _bonusAnswered = "none";
    private string _hazardAlert = string.Empty;

    // --- State Jeu 2: Défi Chrono 30s ---
    private readonly System.Windows.Forms.Timer _chronoTimer;
    private string _chronoPhase = "ready"; // ready | playing | finished
    private int _chronoTimeLeft = 30;
    private List<ChronoQuizQuestion> _chronoDeck = new();
    private int _chronoIdx, _chronoScore, _chronoStreak, _chronoMaxStreak, _chronoCorrect;
    private string _chronoFlash = string.Empty;
    private bool _chronoFlashOk;
    private Label? _chronoTimeLbl;
    private ProgressBar? _chronoProgressBar;

    // --- State Jeu 3: Tidinit & Tbal ---
    private bool _glissandoMode = true;
    private string? _activeNoteId;
    private string? _activeDrumZone;
    private string _lastInstrumentLbl = "Touchez une corde du Tidinit ou frappez le Tbal (A..H / J,K)";
    private string _tidinitMode = "free"; // free | challenge
    private string _challengeId = DakhlaContentCatalog.MusicalChallenges[0].Id;
    private int _challengeCursor;
    private string? _challengeMsg;
    private bool _isRecording;
    private DateTime _recStart;
    private readonly List<RecordedHit> _recordedHits = new();
    private DoubleBufferedPanel? _tidinitCanvas;
    private DoubleBufferedPanel? _tbalCanvas;
    private BorderedCard? _challengePanel;
    private Label? _lblLastNote;

    private readonly System.Windows.Forms.Timer _hubAnimTimer;
    private float _hubAnimPhase;
    private readonly List<Control> _hubAnimPanels = new();

    public GamesHubView(DakhlaProgressState state, HassaniAudioEngine audio, Action onProgressChanged, Action<string> notify)
    {
        _state = state;
        _audio = audio;
        _onProgressChanged = onProgressChanged;
        _notify = notify;

        _expTimer = new System.Windows.Forms.Timer { Interval = 16 };
        _expTimer.Tick += ExpTimer_Tick;

        _chronoTimer = new System.Windows.Forms.Timer { Interval = 1000 };
        _chronoTimer.Tick += ChronoTimer_Tick;

        _hubAnimTimer = new System.Windows.Forms.Timer { Interval = 45 };
        _hubAnimTimer.Tick += (_, _) =>
        {
            _hubAnimPhase += 0.06f;
            foreach (var p in _hubAnimPanels)
            {
                if (!p.IsDisposed) p.Invalidate();
            }
        };
        VisibleChanged += (_, _) => _hubAnimTimer.Enabled = Visible && _activeTab == "hub";

        Rebuild();
        _hubAnimTimer.Start();
    }

    public void ShowGame(string tab)
    {
        if (_activeTab == tab)
        {
            _hubAnimTimer.Enabled = Visible && tab == "hub";
            return;
        }
        _activeTab = tab;
        if (tab != "explorer") _expTimer.Stop();
        if (tab != "chrono") _chronoTimer.Stop();
        _hubAnimTimer.Enabled = Visible && tab == "hub";
        Rebuild();
    }

    public void StopAllLoops()
    {
        _expTimer.Stop();
        _chronoTimer.Stop();
        _hubAnimTimer.Stop();
        _heldKeys.Clear();
    }

    public bool HandleKeyDown(Keys key)
    {
        if (_activeTab == "explorer")
        {
            if (_expPhase == "TITLE" && (key == Keys.Enter || key == Keys.Space))
            {
                StartExplorerRun();
                return true;
            }
            if (_expPhase == "PLAYING")
            {
                if (key == Keys.Space)
                {
                    TriggerBoost();
                    return true;
                }
                if (key is Keys.W or Keys.S or Keys.A or Keys.D or Keys.Up or Keys.Down or Keys.Left or Keys.Right)
                {
                    _heldKeys.Add(key);
                    _pointerTarget = null;
                    return true;
                }
            }
        }
        else if (_activeTab == "chrono" && _chronoPhase == "playing")
        {
            if (key == Keys.V || key == Keys.Left) { AnswerChrono(true); return true; }
            if (key == Keys.F || key == Keys.Right) { AnswerChrono(false); return true; }
        }
        else if (_activeTab == "tidinit")
        {
            string kStr = key.ToString().ToUpperInvariant();
            var matched = DakhlaContentCatalog.TidinitNotes.FirstOrDefault(n => n.KeyHint == kStr);
            if (matched != null) { PlayTidinitNote(matched); return true; }
            if (key == Keys.J || key == Keys.Space) { PlayTbalZone("doum"); return true; }
            if (key == Keys.K) { PlayTbalZone("tak"); return true; }
        }
        return false;
    }

    public void HandleKeyUp(Keys key) => _heldKeys.Remove(key);

    public void Rebuild()
    {
        ClearSections();
        _hubAnimPanels.Clear();
        _chronoTimeLbl = null;
        _chronoProgressBar = null;

        var nav = UiFactory.MakeFlowRow(10);
        foreach (var (id, lbl) in new[]
                 {
                     ("hub", "Accueil Espace Jeux"),
                     ("explorer", "1. Dakhla Explorer 2D"),
                     ("chrono", "2. Défi Chrono 30s"),
                     ("tidinit", "3. Atelier Tidinit & Tbal")
                 })
        {
            bool act = _activeTab == id;
            var b = UiFactory.MakeButton(lbl, act ? SahrawiPalette.Indigo : Color.White,
                act ? Color.White : SahrawiPalette.Indigo, 0, 36);
            string c = id;
            b.Click += (_, _) => ShowGame(c);
            nav.Controls.Add(b);
        }
        AddSection(nav, 10);

        switch (_activeTab)
        {
            case "explorer":
                BuildExplorerView();
                break;
            case "chrono":
                BuildChronoView();
                break;
            case "tidinit":
                BuildTidinitView();
                break;
            default:
                BuildHubView();
                break;
        }

        _hubAnimTimer.Enabled = Visible && _activeTab == "hub";
        FinishLayout(resetScroll: false);
    }

    private void BuildHubView()
    {
        var hero = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.IndigoDeep, 22, 16);
        hero.AddRow(new SahrawiMotifStrip(darkTone: true), 10);
        hero.AddRow(UiFactory.MakeText("Espace Jeux & Culture · 3 expériences interactives complètes", 9.2f, FontStyle.Bold, SahrawiPalette.GoldSoft), 4);
        hero.AddRow(UiFactory.MakeText("Apprendre Dakhla en naviguant, en jouant et en composant", 16f, FontStyle.Bold, Color.White), 0);
        AddSection(hero, 14);

        var grid = UiFactory.MakeGrid(33.33f, 33.33f, 33.33f);
        var cards = new (string Tab, string Title, string Tag, string Desc, string Status, Color Accent)[]
        {
            ("explorer", "Dakhla Explorer 2D", "Navigation Lagune · +250 XP",
             "Pilotez un catamaran sur la baie de Dakhla (souris ou WASD/Flèches), collectez 10 perles du vent, évitez les bancs de sable et explorez les 5 sites clés.",
             _state.GameReward?.Completed == true ? $"✓ Terminé ({_state.GameReward.BestScoreXp} XP)" : "À explorer",
             SahrawiPalette.Lagoon),
            ("chrono", "Défi Chrono « Vrai ou Faux »", "Sprint 30 s · +100 XP",
             "Enchaînez les bonnes réponses en 30 secondes avec multiplicateurs Combo x2 / x3. 5 bonnes réponses débloquent le badge Éclair du Sahara.",
             _state.ChronoCompleted ? $"✓ Record : {_state.ChronoBestScore} XP (Série {_state.ChronoBestStreak})" : "Record : " + _state.ChronoBestScore + " XP",
             SahrawiPalette.Amber),
            ("tidinit", "Atelier Tidinit & Tbal", "Instrument WAV · +120 XP",
             "Jouez du luth sahraoui Tidinit (cordes Karplus-Strong) et du tambour Tbal (Doum / Tak) en audio WAV réel, enregistrez une boucle et relevez le Défi Azawan.",
             _state.InstrumentMastered ? "✓ Badge Maître de l’Azawan débloqué" : "Jeu libre & 3 défis musicaux",
             SahrawiPalette.Emerald)
        };

        for (int i = 0; i < cards.Length; i++)
        {
            var c = cards[i];
            var card = UiFactory.MakeGridCard(Color.White, SahrawiPalette.BorderSand, 16);
            card.AccentStripe = c.Accent;

            var animBanner = new DoubleBufferedPanel
            {
                Height = 112,
                MinimumSize = new Size(0, 112),
                BackColor = SahrawiPalette.IndigoDeep,
                Cursor = Cursors.Hand
            };
            string tabCopy = c.Tab;
            animBanner.Paint += (_, e) => SahrawiArtRenderer.DrawGameCardBanner(
                e.Graphics, new RectangleF(0, 0, animBanner.Width, animBanner.Height), tabCopy, _hubAnimPhase);
            animBanner.Click += (_, _) => ShowGame(tabCopy);
            _hubAnimPanels.Add(animBanner);
            card.AddRow(animBanner, 10);

            card.AddRow(UiFactory.MakeMonoText(c.Tag, 9f, FontStyle.Bold, c.Accent), 4);
            card.AddRow(UiFactory.MakeText(c.Title, 13.5f, FontStyle.Bold, SahrawiPalette.Indigo), 8);
            card.AddRow(UiFactory.MakeText(c.Desc, 9.2f, FontStyle.Regular, SahrawiPalette.SlateText), 10);
            card.AddRow(UiFactory.MakeText(c.Status, 9f, FontStyle.Bold, c.Accent), 12);

            var playBtn = UiFactory.MakeFullWidthButton("Lancer →", c.Accent, Color.White, 38);
            playBtn.Margin = new Padding(0);
            playBtn.Click += (_, _) => ShowGame(tabCopy);
            card.AddRow(playBtn, 0);

            UiFactory.AddGridCell(grid, card, i, 0, 12);
        }
        AddSection(grid, 0);
    }

    // ==================== JEU 1 : DAKHLA EXPLORER 2D ====================

    private void BuildExplorerView()
    {
        var bar = new BorderedCard(SahrawiPalette.IndigoDeep, SahrawiPalette.Lagoon, 18, 10);
        var hudGrid = UiFactory.MakeGrid(78f, 22f);
        _expHudLbl = UiFactory.MakeMonoText("", 9.8f, FontStyle.Bold, Color.White);
        _expHudLbl.Anchor = AnchorStyles.Left;
        UiFactory.AddGridCell(hudGrid, _expHudLbl, 0, 0, 12);

        var btnRestart = UiFactory.MakeButton("↺ Recommencer", SahrawiPalette.Amber, Color.White, 0, 34);
        btnRestart.Anchor = AnchorStyles.Right;
        btnRestart.Margin = new Padding(0);
        btnRestart.Click += (_, _) => StartExplorerRun();
        UiFactory.AddGridCell(hudGrid, btnRestart, 1, 0, 0);

        bar.AddRow(hudGrid, 0);
        AddSection(bar, 10);

        var canvasCard = new BorderedCard(SahrawiPalette.IndigoDeep, SahrawiPalette.Lagoon, 2, 2);
        _expCanvas = new DoubleBufferedPanel
        {
            Height = 560,
            MinimumSize = new Size(0, 520),
            BackColor = Color.FromArgb(6, 26, 43),
            Cursor = Cursors.Cross
        };
        _expCanvas.Paint += PaintExplorerWorld;
        _expCanvas.Resize += (_, _) => CenterExplorerOverlay();
        _expCanvas.MouseDown += (_, e) =>
        {
            if (_expPhase != "PLAYING" || _expCanvas.Width == 0 || _expCanvas.Height == 0) return;
            _pointerTarget = new PointF(e.X * (1200f / _expCanvas.Width), e.Y * (720f / _expCanvas.Height));
        };

        _expOverlay = new BorderedCard(Color.White, SahrawiPalette.Amber, 24, 20)
        {
            Visible = false,
            Margin = new Padding(0)
        };
        _expCanvas.Controls.Add(_expOverlay);

        canvasCard.AddRow(_expCanvas, 0);
        AddSection(canvasCard, 0);

        SyncExplorerOverlay();
        SyncExplorerHud();
        _expTimer.Start();
    }

    private void CenterExplorerOverlay()
    {
        if (_expCanvas == null || _expOverlay == null || !_expOverlay.Visible) return;
        int targetW = Math.Min(720, Math.Max(460, _expCanvas.Width - 64));
        _expOverlay.MinimumSize = new Size(targetW, 0);
        _expOverlay.MaximumSize = new Size(targetW, 0);
        _expOverlay.PerformLayout();
        int ox = Math.Max(16, (_expCanvas.Width - _expOverlay.Width) / 2);
        int oy = Math.Max(16, (_expCanvas.Height - _expOverlay.Height) / 2);
        _expOverlay.Location = new Point(ox, oy);
    }

    private void StartExplorerRun()
    {
        _boatX = 520f; _boatY = 295f; _vx = 0f; _vy = 0f; _angle = -0.35f; _squash = 1f;
        _boostTimer = 0f; _boostCooldown = 0f; _damageFlash = 0f; _shakeMag = 0f; _elapsedTime = 0f;
        _pointerTarget = null;
        _heldKeys.Clear();
        _discoveredIds.Clear();
        _pearls.Clear();
        for (int i = 0; i < InitialPearls.Length; i++)
            _pearls.Add(new PearlObj { X = InitialPearls[i].X, Y = InitialPearls[i].Y, Phase = i * 0.7f });
        _bursts.Clear();
        _bonusQuizXp = 0;
        _activeDiscovery = null;
        _bonusAnswered = "none";
        _hazardAlert = string.Empty;
        _expPhase = "PLAYING";
        _audio.PlayWindBoostOrChimeCompat();
        SyncExplorerOverlay();
        SyncExplorerHud();
        _expTimer.Start();
    }

    private void TriggerBoost()
    {
        if (_expPhase != "PLAYING" || _boostCooldown > 0f) return;
        _boostTimer = 0.65f;
        _boostCooldown = 2.6f;
        _squash = 1.24f;
        _vx += MathF.Cos(_angle) * 260f;
        _vy += MathF.Sin(_angle) * 260f;
        SpawnBurst(_boatX, _boatY, Color.FromArgb(103, 232, 249), 12);
        _audio.PlayPearlSfx();
    }

    private void SpawnBurst(float x, float y, Color col, int count)
    {
        var rng = Random.Shared;
        for (int i = 0; i < count; i++)
        {
            double ang = (Math.PI * 2 * i) / count + rng.NextDouble() * 0.4;
            float spd = 65f + (float)rng.NextDouble() * 140f;
            _bursts.Add(new BurstParticle
            {
                X = x, Y = y,
                Vx = (float)Math.Cos(ang) * spd,
                Vy = (float)Math.Sin(ang) * spd,
                MaxLife = 0.45f + (float)rng.NextDouble() * 0.35f,
                Size = 2.5f + (float)rng.NextDouble() * 3f,
                Col = col
            });
        }
    }

    private void ExpTimer_Tick(object? sender, EventArgs e)
    {
        if (_activeTab != "explorer" || _expCanvas == null) return;
        const float dt = 0.016f;
        _waterTime += dt;

        if (_expPhase == "TITLE")
        {
            _boatX = 560f + MathF.Cos(_waterTime * 0.45f) * 95f;
            _boatY = 305f + MathF.Sin(_waterTime * 0.65f) * 55f;
            _angle = MathF.Atan2(MathF.Cos(_waterTime * 0.65f) * 35f, -MathF.Sin(_waterTime * 0.45f) * 42f);
        }
        else if (_expPhase == "PLAYING")
        {
            _elapsedTime += dt;
            _boostTimer = Math.Max(0f, _boostTimer - dt);
            _boostCooldown = Math.Max(0f, _boostCooldown - dt);
            _damageFlash = Math.Max(0f, _damageFlash - dt * 3f);
            _shakeMag = Math.Max(0f, _shakeMag - dt * 28f);
            _squash += (1f - _squash) * Math.Min(1f, dt * 10f);

            float ix = 0f, iy = 0f;
            if (_heldKeys.Contains(Keys.W) || _heldKeys.Contains(Keys.Up)) iy -= 1f;
            if (_heldKeys.Contains(Keys.S) || _heldKeys.Contains(Keys.Down)) iy += 1f;
            if (_heldKeys.Contains(Keys.A) || _heldKeys.Contains(Keys.Left)) ix -= 1f;
            if (_heldKeys.Contains(Keys.D) || _heldKeys.Contains(Keys.Right)) ix += 1f;

            if (ix == 0f && iy == 0f && _pointerTarget.HasValue)
            {
                float dx = _pointerTarget.Value.X - _boatX;
                float dy = _pointerTarget.Value.Y - _boatY;
                float dist = MathF.Sqrt(dx * dx + dy * dy);
                if (dist > 14f) { ix = dx / dist; iy = dy / dist; }
                else _pointerTarget = null;
            }

            float len = MathF.Sqrt(ix * ix + iy * iy);
            if (len > 0f)
            {
                ix /= len; iy /= len;
                float accel = _boostTimer > 0f ? 920f : 580f;
                _vx += ix * accel * dt;
                _vy += iy * accel * dt;
            }

            float drag = MathF.Exp(-2.8f * dt);
            _vx *= drag; _vy *= drag;
            float maxSpd = _boostTimer > 0f ? 390f : 250f;
            float spd = MathF.Sqrt(_vx * _vx + _vy * _vy);
            if (spd > maxSpd) { _vx = (_vx / spd) * maxSpd; _vy = (_vy / spd) * maxSpd; }

            _boatX = Math.Clamp(_boatX + _vx * dt, 255f, 1060f);
            _boatY = Math.Clamp(_boatY + _vy * dt, 85f, 655f);

            if (spd > 18f)
            {
                float targetAng = MathF.Atan2(_vy, _vx);
                float diff = targetAng - _angle;
                while (diff > MathF.PI) diff -= MathF.PI * 2f;
                while (diff < -MathF.PI) diff += MathF.PI * 2f;
                _angle += diff * Math.Min(1f, dt * 11f);
            }

            foreach (var bar in Sandbars)
            {
                float dx = _boatX - bar.X, dy = _boatY - bar.Y;
                float cos = MathF.Cos(-bar.Angle), sin = MathF.Sin(-bar.Angle);
                float lx = dx * cos - dy * sin, ly = dx * sin + dy * cos;
                float norm = (lx * lx) / (bar.Rx * bar.Rx) + (ly * ly) / (bar.Ry * bar.Ry);
                if (norm < 1.05f && _damageFlash <= 0.1f)
                {
                    float plen = Math.Max(1f, MathF.Sqrt(dx * dx + dy * dy));
                    _vx = (dx / plen) * 220f; _vy = (dy / plen) * 220f;
                    _shakeMag = 8f; _damageFlash = 0.85f; _squash = 0.78f;
                    _pointerTarget = null;
                    _hazardAlert = $"Attention : {bar.Label} évité !";
                    SpawnBurst(_boatX, _boatY, SahrawiPalette.GoldSoft, 10);
                    _audio.PlaySandbarBumpSfx();
                }
            }

            foreach (var p in _pearls)
            {
                if (p.Collected) continue;
                float dx = _boatX - p.X, dy = _boatY - p.Y;
                if (MathF.Sqrt(dx * dx + dy * dy) < 30f)
                {
                    p.Collected = true;
                    SpawnBurst(p.X, p.Y, SahrawiPalette.Gold, 12);
                    _audio.PlayPearlSfx();
                }
            }

            foreach (var lm in Landmarks)
            {
                if (_discoveredIds.Contains(lm.Id)) continue;
                float dx = _boatX - lm.X, dy = _boatY - lm.Y;
                if (MathF.Sqrt(dx * dx + dy * dy) < lm.Radius + 14f)
                {
                    _discoveredIds.Add(lm.Id);
                    _heldKeys.Clear();
                    _pointerTarget = null;
                    _activeDiscovery = lm;
                    _bonusAnswered = "none";
                    _hazardAlert = string.Empty;
                    _expPhase = "DISCOVERY";
                    SpawnBurst(lm.X, lm.Y, SahrawiPalette.Emerald, 20);
                    _audio.PlayVictoryFanfare();
                    SyncExplorerOverlay();
                    break;
                }
            }

            for (int i = _bursts.Count - 1; i >= 0; i--)
            {
                var b = _bursts[i];
                b.Life += dt; b.X += b.Vx * dt; b.Y += b.Vy * dt;
                if (b.Life >= b.MaxLife) _bursts.RemoveAt(i);
            }

            SyncExplorerHud();
        }

        _expCanvas.Invalidate();
    }

    private void SyncExplorerHud()
    {
        if (_expHudLbl == null) return;
        int pCount = _pearls.Count(p => p.Collected);
        int boostPct = _boostCooldown <= 0f ? 100 : (int)Math.Round(((2.6f - _boostCooldown) / 2.6f) * 100f);
        int sec = (int)_elapsedTime;
        _expHudLbl.Text = $"Repères : {_discoveredIds.Count}/5  |  Perles : {pCount}/10  |  Chrono : {sec / 60:00}:{sec % 60:00}  |  Boost [Espace] : {boostPct}%  {_hazardAlert}";
    }

    private void SyncExplorerOverlay()
    {
        if (_expOverlay == null) return;
        _expOverlay.SuspendLayout();
        _expOverlay.Controls.Clear();
        _expOverlay.RowStyles.Clear();
        _expOverlay.RowCount = 0;

        if (_expPhase == "TITLE")
        {
            _expOverlay.Visible = true;
            _expOverlay.AddRow(UiFactory.MakeText("Dakhla Explorer · Cap sur la Lagune", 16.5f, FontStyle.Bold, SahrawiPalette.Indigo), 8);
            _expOverlay.AddRow(UiFactory.MakeText(
                "Naviguez sur la lagune de Dakhla (cliquez dans l’eau ou utilisez WASD / Flèches + Espace pour le Boost Alizé). Explorez les 5 sites emblématiques et collectez les perles du vent !",
                10f, FontStyle.Regular, SahrawiPalette.SlateText), 16);
            var startBtn = UiFactory.MakeButton("▶ Démarrer l’exploration", SahrawiPalette.Amber, Color.White, 0, 42);
            startBtn.Margin = new Padding(0);
            startBtn.Click += (_, _) => StartExplorerRun();
            _expOverlay.AddRow(startBtn, 0);
        }
        else if (_expPhase == "DISCOVERY" && _activeDiscovery != null)
        {
            _expOverlay.Visible = true;
            var lm = _activeDiscovery;
            _expOverlay.AddRow(UiFactory.MakeMonoText($"REPÈRE {_discoveredIds.Count}/5 DÉCOUVERT · {lm.Zone} · {lm.Gps}",
                8.8f, FontStyle.Bold, SahrawiPalette.Lagoon), 4);
            _expOverlay.AddRow(UiFactory.MakeText(lm.Name, 14.5f, FontStyle.Bold, SahrawiPalette.Indigo), 4);
            _expOverlay.AddRow(UiFactory.MakeText(lm.Hassani, 9.8f, FontStyle.Bold, SahrawiPalette.Amber), 6);
            _expOverlay.AddRow(UiFactory.MakeText(lm.Fact, 9.4f, FontStyle.Regular, SahrawiPalette.SlateText), 12);
            _expOverlay.AddRow(UiFactory.MakeText($"Question bonus (+30 XP) : {lm.BonusQ}", 9.6f, FontStyle.Bold, SahrawiPalette.Indigo), 8);

            for (int i = 0; i < lm.Options.Length; i++)
            {
                int idx = i;
                bool correct = idx == lm.CorrectIndex;
                Color bg = _bonusAnswered == "none" ? SahrawiPalette.SandBg : correct ? Color.FromArgb(236, 253, 245) : Color.White;
                var ob = UiFactory.MakeFullWidthButton(lm.Options[i], bg, SahrawiPalette.Indigo, 38);
                ob.TextAlign = ContentAlignment.MiddleLeft;
                ob.Padding = new Padding(12, 4, 12, 4);
                ob.Enabled = _bonusAnswered == "none";
                ob.Click += (_, _) =>
                {
                    if (correct) { _bonusQuizXp += 30; _bonusAnswered = "correct"; _audio.PlayPearlSfx(); }
                    else _bonusAnswered = "wrong";
                    SyncExplorerOverlay();
                };
                _expOverlay.AddRow(ob, 6);
            }

            var contBtn = UiFactory.MakeButton(
                _discoveredIds.Count == Landmarks.Length ? "Voir mes récompenses →" : "Poursuivre la navigation →",
                SahrawiPalette.Lagoon, Color.White, 0, 40);
            contBtn.Margin = new Padding(0, 8, 0, 0);
            contBtn.Click += (_, _) =>
            {
                _activeDiscovery = null;
                if (_discoveredIds.Count == Landmarks.Length)
                {
                    int pearlsCount = _pearls.Count(p => p.Collected);
                    int totalEarned = 250 + pearlsCount * 10 + _bonusQuizXp;
                    _state.GameReward = new GameRewardRecord
                    {
                        Completed = true,
                        BestScoreXp = Math.Max(_state.GameReward?.BestScoreXp ?? 0, totalEarned),
                        PearlsCollected = Math.Max(_state.GameReward?.PearlsCollected ?? 0, pearlsCount),
                        BestTimeSeconds = (int)_elapsedTime,
                        UnlockedRewards = DakhlaContentCatalog.TouristRewards.Select(r => r.Code).ToList(),
                        CompletedAt = DateTime.UtcNow.ToString("O")
                    };
                    _audio.PlayVictoryFanfare();
                    _onProgressChanged();
                    _notify($"Expédition Dakhla Explorer terminée (+{totalEarned} XP · Badge Capitaine de la Lagune) !");
                    _expPhase = "VICTORY";
                }
                else
                {
                    _expPhase = "PLAYING";
                }
                SyncExplorerOverlay();
            };
            _expOverlay.AddRow(contBtn, 0);
        }
        else if (_expPhase == "VICTORY")
        {
            _expOverlay.Visible = true;
            int pearlsCount = _pearls.Count(p => p.Collected);
            int totalEarned = 250 + pearlsCount * 10 + _bonusQuizXp;
            _expOverlay.AddRow(UiFactory.MakeText("Félicitations ! Expédition accomplie (5/5 repères)", 15f, FontStyle.Bold, SahrawiPalette.Emerald), 6);
            _expOverlay.AddRow(UiFactory.MakeMonoText($"+{totalEarned} XP gagnés · {pearlsCount}/10 Perles · Badge Capitaine débloqué", 10.2f, FontStyle.Bold, SahrawiPalette.Amber), 12);

            foreach (var r in DakhlaContentCatalog.TouristRewards)
            {
                _expOverlay.AddRow(UiFactory.MakeText($"[{r.Code}] {r.Title} — {r.Benefit}", 9.2f, FontStyle.Bold, SahrawiPalette.Indigo), 6);
            }

            var btnRow = UiFactory.MakeFlowRow(0);
            btnRow.Margin = new Padding(0, 10, 0, 0);
            var replayBtn = UiFactory.MakeButton("↺ Rejouer la traversée", SahrawiPalette.Indigo, Color.White, 0, 40);
            replayBtn.Click += (_, _) => StartExplorerRun();
            btnRow.Controls.Add(replayBtn);

            var backBtn = UiFactory.MakeButton("Retour Espace Jeux", SahrawiPalette.SandSoft, SahrawiPalette.Indigo, 0, 40);
            backBtn.Click += (_, _) => ShowGame("hub");
            btnRow.Controls.Add(backBtn);
            _expOverlay.AddRow(btnRow, 0);
        }
        else
        {
            _expOverlay.Visible = false;
        }

        _expOverlay.ResumeLayout(true);
        CenterExplorerOverlay();
    }

    private void PaintExplorerWorld(object? sender, PaintEventArgs e)
    {
        if (_expCanvas == null) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float sx = _expCanvas.Width / 1200f;
        float sy = _expCanvas.Height / 720f;
        g.ScaleTransform(sx, sy);

        if (_shakeMag > 0.2f)
        {
            g.TranslateTransform((float)(Random.Shared.NextDouble() - 0.5) * _shakeMag,
                                 (float)(Random.Shared.NextDouble() - 0.5) * _shakeMag);
        }

        using (var ocean = new LinearGradientBrush(new PointF(0, 0), new PointF(1200, 720),
                   Color.FromArgb(7, 42, 71), Color.FromArgb(14, 77, 116)))
            g.FillRectangle(ocean, 0, 0, 1200, 720);

        using (var lagPath = new GraphicsPath())
        {
            lagPath.AddBezier(310, 670, 370, 490, 440, 260, 620, 105);
            lagPath.AddBezier(620, 105, 750, 45, 960, 75, 1015, 200);
            lagPath.AddBezier(1015, 200, 1060, 320, 960, 520, 860, 665);
            lagPath.CloseFigure();
            using var lagBrush = new LinearGradientBrush(new PointF(350, 80), new PointF(980, 650),
                Color.FromArgb(14, 116, 144), Color.FromArgb(20, 151, 179));
            g.FillPath(lagBrush, lagPath);
        }

        using (var eastShore = new GraphicsPath())
        {
            eastShore.AddLines(new PointF[] { new(1200, 0), new(1200, 720), new(840, 720), new(1015, 200), new(820, 65), new(755, 0) });
            eastShore.CloseFigure();
            using var br = new SolidBrush(Color.FromArgb(232, 216, 185));
            g.FillPath(br, eastShore);
        }
        using (var penShore = new GraphicsPath())
        {
            penShore.AddLines(new PointF[] { new(645, 0), new(755, 0), new(640, 95), new(440, 350), new(355, 585), new(290, 595), new(445, 200) });
            penShore.CloseFigure();
            using var br = new SolidBrush(Color.FromArgb(242, 229, 203));
            g.FillPath(br, penShore);
        }

        using (var rimPen = new Pen(Color.FromArgb(120, 254, 240, 138), 2f))
        using (var sandBr = new SolidBrush(Color.FromArgb(229, 207, 160)))
        {
            foreach (var bar in Sandbars)
            {
                var prev = g.Transform;
                g.TranslateTransform(bar.X, bar.Y);
                g.RotateTransform(bar.Angle * 57.3f);
                g.DrawEllipse(rimPen, -bar.Rx * 1.12f, -bar.Ry * 1.15f, bar.Rx * 2.24f, bar.Ry * 2.3f);
                g.FillEllipse(sandBr, -bar.Rx, -bar.Ry, bar.Rx * 2f, bar.Ry * 2f);
                g.Transform = prev;
            }
        }

        using (var glowBr = new SolidBrush(Color.FromArgb(65, 251, 191, 36)))
        using (var coreBr = new SolidBrush(SahrawiPalette.Gold))
        {
            foreach (var p in _pearls)
            {
                if (p.Collected) continue;
                float bob = MathF.Sin(_waterTime * 2.5f + p.Phase) * 3f;
                g.FillEllipse(glowBr, p.X - 13, p.Y + bob - 13, 26, 26);
                g.FillEllipse(coreBr, p.X - 7, p.Y + bob - 7, 14, 14);
            }
        }

        using var fLm = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        foreach (var lm in Landmarks)
        {
            bool done = _discoveredIds.Contains(lm.Id);
            float pulse = 1f + MathF.Sin(_waterTime * 2.4f + lm.Order) * 0.08f;
            float r = lm.Radius * pulse;
            using var ringPen = new Pen(done ? Color.FromArgb(165, 52, 211, 153) : Color.FromArgb(175, 255, 255, 255), 2f);
            using var nodeBr = new SolidBrush(done ? SahrawiPalette.Emerald : Color.FromArgb(8, 35, 56));
            using var nodePen = new Pen(done ? Color.LightGreen : Color.SkyBlue, 2.5f);
            g.DrawEllipse(ringPen, lm.X - r, lm.Y - r, r * 2f, r * 2f);
            g.FillEllipse(nodeBr, lm.X - 16, lm.Y - 16, 32, 32);
            g.DrawEllipse(nodePen, lm.X - 16, lm.Y - 16, 32, 32);
            g.DrawString(done ? "✓" : lm.Order.ToString(), fLm, Brushes.White, new RectangleF(lm.X - 16, lm.Y - 16, 32, 32), sf);
            g.DrawString(lm.Name, fLm, Brushes.White, new RectangleF(lm.X - 95, lm.Y + 22, 190, 22), sf);
        }

        foreach (var b in _bursts)
        {
            int a = Math.Clamp((int)((1f - b.Life / b.MaxLife) * 255f), 0, 255);
            using var bBr = new SolidBrush(Color.FromArgb(a, b.Col));
            g.FillEllipse(bBr, b.X - b.Size, b.Y - b.Size, b.Size * 2f, b.Size * 2f);
        }

        var bPrev = g.Transform;
        g.TranslateTransform(_boatX, _boatY);
        g.RotateTransform(_angle * 57.2958f);
        g.ScaleTransform(_squash, 2f - _squash);
        using (var hullBr = new SolidBrush(_damageFlash > 0.2f ? Color.LightCoral : Color.White))
        using (var hullPen = new Pen(SahrawiPalette.Indigo, 2f))
        using (var sailBr = new SolidBrush(_boostTimer > 0f ? SahrawiPalette.Gold : SahrawiPalette.Lagoon))
        {
            g.FillPolygon(hullBr, new PointF[] { new(22, 0), new(-14, -12), new(-10, 0), new(-14, 12) });
            g.DrawPolygon(hullPen, new PointF[] { new(22, 0), new(-14, -12), new(-10, 0), new(-14, 12) });
            g.FillPolygon(sailBr, new PointF[] { new(8, -2), new(-10, -14), new(-8, 2) });
        }
        g.Transform = bPrev;
    }

    // ==================== JEU 2 : DÉFI CHRONO 30s ====================

    private void BuildChronoView()
    {
        var hdr = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 22, 16);
        var hdrGrid = UiFactory.MakeGrid(68f, 32f);

        var hLeft = new BorderedCard(Color.White, Color.White, 0, 0) { Margin = new Padding(0) };
        hLeft.AddRow(UiFactory.MakeText("Défi Chrono : Vrai ou Faux sur Dakhla (30 s)", 15f, FontStyle.Bold, SahrawiPalette.Indigo), 4);
        hLeft.AddRow(UiFactory.MakeText("5 bonnes réponses débloquent le badge Éclair du Sahara (+100 XP). Raccourcis : V / Gauche = VRAI · F / Droite = FAUX.",
            9.2f, FontStyle.Regular, SahrawiPalette.SlateText), 0);

        var recLbl = UiFactory.MakeMonoText($"Record : {_state.ChronoBestScore} XP · Série : {_state.ChronoBestStreak}",
            10f, FontStyle.Bold, SahrawiPalette.Amber);
        recLbl.Anchor = AnchorStyles.Right;

        UiFactory.AddGridCell(hdrGrid, hLeft, 0, 0, 12);
        UiFactory.AddGridCell(hdrGrid, recLbl, 1, 0, 0);
        hdr.AddRow(hdrGrid, 0);
        AddSection(hdr, 14);

        if (_chronoPhase == "ready")
        {
            var card = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.IndigoDeep, 28, 26);
            card.AddRow(new SahrawiMotifStrip(darkTone: true), 16);
            var t = UiFactory.MakeText("Prêt pour le sprint de 30 secondes ?", 17f, FontStyle.Bold, Color.White);
            t.TextAlign = ContentAlignment.MiddleCenter;
            card.AddRow(t, 8);
            var sub = UiFactory.MakeText("Enchaînez les bonnes réponses pour activer les combos x2 et x3.", 10.5f, FontStyle.Regular, Color.LightGray);
            sub.TextAlign = ContentAlignment.MiddleCenter;
            card.AddRow(sub, 18);

            var startFlow = UiFactory.MakeFlowRow(0);
            startFlow.Anchor = AnchorStyles.None;
            var startBtn = UiFactory.MakeButton("▶ Démarrer les 30 secondes", SahrawiPalette.Gold, SahrawiPalette.Indigo, 0, 44);
            startBtn.Click += (_, _) => StartChronoRun();
            startFlow.Controls.Add(startBtn);
            card.AddRow(startFlow, 6);
            AddSection(card, 0);
        }
        else if (_chronoPhase == "playing")
        {
            var q = _chronoDeck[_chronoIdx % _chronoDeck.Count];
            int mult = _chronoStreak >= 4 ? 3 : _chronoStreak >= 2 ? 2 : 1;

            var card = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 0, 0);

            var topBar = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.Indigo, 22, 14) { Margin = new Padding(0) };
            var barGrid = UiFactory.MakeGrid(50f, 50f);
            _chronoTimeLbl = UiFactory.MakeMonoText($"TEMPS : 00:{_chronoTimeLeft:00}", 14.5f, FontStyle.Bold,
                _chronoTimeLeft <= 7 ? Color.LightCoral : Color.White);
            var scoreLbl = UiFactory.MakeMonoText($"Série {_chronoStreak} · Combo x{mult} · {_chronoScore} XP",
                11.5f, FontStyle.Bold, SahrawiPalette.GoldSoft);
            scoreLbl.Anchor = AnchorStyles.Right;
            UiFactory.AddGridCell(barGrid, _chronoTimeLbl, 0, 0, 12);
            UiFactory.AddGridCell(barGrid, scoreLbl, 1, 0, 0);
            topBar.AddRow(barGrid, 10);

            _chronoProgressBar = new ProgressBar
            {
                Height = 12,
                Minimum = 0,
                Maximum = 30,
                Value = Math.Clamp(_chronoTimeLeft, 0, 30),
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            };
            topBar.AddRow(_chronoProgressBar, 0);
            card.AddRow(topBar, 18);

            var qBody = new BorderedCard(Color.White, Color.White, 28, 12) { Margin = new Padding(0) };
            qBody.AddRow(UiFactory.MakeMonoText($"Question {_chronoIdx + 1} · {q.Category}", 9.5f, FontStyle.Bold, SahrawiPalette.Amber), 8);
            qBody.AddRow(UiFactory.MakeText(q.Statement, 14f, FontStyle.Bold, SahrawiPalette.Indigo), 18);

            var btnGrid = UiFactory.MakeGrid(50f, 50f);
            var btnT = UiFactory.MakeFullWidthButton("✓ VRAI (V)", Color.FromArgb(236, 253, 245), SahrawiPalette.Emerald, 54);
            btnT.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            btnT.Click += (_, _) => AnswerChrono(true);

            var btnF = UiFactory.MakeFullWidthButton("✕ FAUX (F)", Color.FromArgb(254, 242, 242), SahrawiPalette.Terracotta, 54);
            btnF.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            btnF.Click += (_, _) => AnswerChrono(false);

            UiFactory.AddGridCell(btnGrid, btnT, 0, 0, 16);
            UiFactory.AddGridCell(btnGrid, btnF, 1, 0, 0);
            qBody.AddRow(btnGrid, 14);

            if (!string.IsNullOrEmpty(_chronoFlash))
            {
                qBody.AddRow(UiFactory.MakeText(_chronoFlash, 9.8f, FontStyle.Bold,
                    _chronoFlashOk ? SahrawiPalette.Emerald : SahrawiPalette.Amber), 8);
            }

            card.AddRow(qBody, 10);
            AddSection(card, 0);
        }
        else
        {
            var card = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.IndigoDeep, 26, 22);
            card.AddRow(new SahrawiMotifStrip(darkTone: true), 14);
            card.AddRow(UiFactory.MakeText($"Chrono terminé · {_chronoCorrect} bonne(s) réponse(s) · {_chronoScore} XP",
                16f, FontStyle.Bold, Color.White), 8);
            card.AddRow(UiFactory.MakeText(
                _chronoCorrect >= 5
                    ? "Objectif atteint : Badge « Éclair du Sahara » débloqué (+100 XP bonus) !"
                    : "Atteignez 5 bonnes réponses lors d’une manche pour débloquer le badge Éclair du Sahara.",
                10.5f, FontStyle.Bold, SahrawiPalette.GoldSoft), 18);

            var againBtn = UiFactory.MakeButton("↺ Rejouer (30 s)", SahrawiPalette.Gold, SahrawiPalette.Indigo, 0, 42);
            againBtn.Margin = new Padding(0);
            againBtn.Click += (_, _) => StartChronoRun();
            card.AddRow(againBtn, 0);
            AddSection(card, 0);
        }
    }

    private void StartChronoRun()
    {
        _chronoDeck = DakhlaContentCatalog.ChronoQuestions.OrderBy(_ => Random.Shared.Next()).ToList();
        _chronoIdx = 0; _chronoScore = 0; _chronoStreak = 0; _chronoMaxStreak = 0; _chronoCorrect = 0;
        _chronoFlash = string.Empty;
        _chronoTimeLeft = 30;
        _chronoPhase = "playing";
        _chronoTimer.Start();
        Rebuild();
    }

    private void AnswerChrono(bool chosenTrue)
    {
        if (_chronoPhase != "playing") return;
        var q = _chronoDeck[_chronoIdx % _chronoDeck.Count];
        bool ok = q.IsTrue == chosenTrue;
        if (ok)
        {
            int mult = _chronoStreak >= 4 ? 3 : _chronoStreak >= 2 ? 2 : 1;
            int pts = 15 * mult;
            _chronoScore += pts;
            _chronoStreak++;
            _chronoCorrect++;
            _chronoMaxStreak = Math.Max(_chronoMaxStreak, _chronoStreak);
            _chronoFlashOk = true;
            _chronoFlash = $"+{pts} XP ({(mult > 1 ? $"Combo x{mult}" : "Exact")}) — {q.Explanation}";
            _audio.PlayPearlSfx();
        }
        else
        {
            _chronoStreak = 0;
            _chronoFlashOk = false;
            _chronoFlash = q.Explanation;
            _audio.PlaySandbarBumpSfx();
        }
        _chronoIdx++;
        Rebuild();
    }

    private void ChronoTimer_Tick(object? sender, EventArgs e)
    {
        if (_chronoPhase != "playing") { _chronoTimer.Stop(); return; }
        _chronoTimeLeft--;
        if (_chronoTimeLeft <= 0)
        {
            _chronoTimeLeft = 0;
            _chronoTimer.Stop();
            _chronoPhase = "finished";
            if (_chronoScore > _state.ChronoBestScore) _state.ChronoBestScore = _chronoScore;
            if (_chronoMaxStreak > _state.ChronoBestStreak) _state.ChronoBestStreak = _chronoMaxStreak;
            if (_chronoCorrect >= 5)
            {
                _state.ChronoCompleted = true;
                _audio.PlayVictoryFanfare();
                _notify("Badge « Éclair du Sahara » débloqué !");
            }
            _onProgressChanged();
            Rebuild();
            return;
        }

        if (_chronoTimeLbl != null)
        {
            _chronoTimeLbl.Text = $"TEMPS : 00:{_chronoTimeLeft:00}";
            _chronoTimeLbl.ForeColor = _chronoTimeLeft <= 7 ? Color.LightCoral : Color.White;
        }
        if (_chronoProgressBar != null)
        {
            _chronoProgressBar.Value = Math.Clamp(_chronoTimeLeft, 0, 30);
        }
    }

    // ==================== JEU 3 : ATELIER TIDINIT & TBAL ====================

    private void BuildTidinitView()
    {
        var hdr = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 20, 14);
        var hdrGrid = UiFactory.MakeGrid(58f, 42f);

        var hLeft = new BorderedCard(Color.White, Color.White, 0, 0) { Margin = new Padding(0) };
        hLeft.AddRow(UiFactory.MakeText("Instrument virtuel WAV temps réel · Synthèse Karplus-Strong", 9f, FontStyle.Bold, SahrawiPalette.Amber), 2);
        hLeft.AddRow(UiFactory.MakeText("Luth Tidinit & Tambour Tbal de Dakhla", 15f, FontStyle.Bold, SahrawiPalette.Indigo), 0);

        var hBtns = UiFactory.MakeFlowRow(0);
        hBtns.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        var btnFree = UiFactory.MakeButton("Jeu libre", _tidinitMode == "free" ? SahrawiPalette.Indigo : SahrawiPalette.SandSoft,
            _tidinitMode == "free" ? Color.White : SahrawiPalette.Indigo, 0, 34);
        btnFree.Click += (_, _) => { _tidinitMode = "free"; _challengeMsg = null; Rebuild(); };
        hBtns.Controls.Add(btnFree);

        var btnChal = UiFactory.MakeButton("Défi Azawan (+120 XP)", _tidinitMode == "challenge" ? SahrawiPalette.Amber : SahrawiPalette.SandSoft,
            _tidinitMode == "challenge" ? Color.White : SahrawiPalette.Indigo, 0, 34);
        btnChal.Margin = new Padding(0, 0, 0, 6);
        btnChal.Click += (_, _) => { _tidinitMode = "challenge"; _challengeCursor = 0; _challengeMsg = null; Rebuild(); };
        hBtns.Controls.Add(btnChal);

        UiFactory.AddGridCell(hdrGrid, hLeft, 0, 0, 12);
        UiFactory.AddGridCell(hdrGrid, hBtns, 1, 0, 0);
        hdr.AddRow(hdrGrid, 0);
        AddSection(hdr, 12);

        if (_tidinitMode == "challenge")
        {
            _challengePanel = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 18, 14);
            BuildChallengePanelContent();
            AddSection(_challengePanel, 12);
        }

        // Scène Dark Indigo Tidinit & Tbal
        var scene = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.IndigoDeep, 20, 16);
        scene.AddRow(new SahrawiMotifStrip(darkTone: true), 10);

        var topBar = UiFactory.MakeGrid(52f, 48f);
        _lblLastNote = UiFactory.MakeText("♪ " + _lastInstrumentLbl, 10f, FontStyle.Bold, SahrawiPalette.GoldSoft);
        UiFactory.AddGridCell(topBar, _lblLastNote, 0, 0, 12);

        var topActions = UiFactory.MakeFlowRow(0);
        topActions.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        var btnGliss = UiFactory.MakeButton($"Glissando hassani : {(_glissandoMode ? "Activé" : "Désactivé")}",
            _glissandoMode ? SahrawiPalette.Gold : SahrawiPalette.IndigoMid,
            _glissandoMode ? SahrawiPalette.Indigo : Color.White, 0, 32);
        btnGliss.Click += (_, _) => { _glissandoMode = !_glissandoMode; Rebuild(); };
        topActions.Controls.Add(btnGliss);

        var btnDemo = UiFactory.MakeButton("▶ Exemple Azawan", SahrawiPalette.Lagoon, Color.White, 0, 32);
        btnDemo.Margin = new Padding(0, 0, 0, 6);
        btnDemo.Click += (_, _) => _audio.PlayAzawanDemoPhrase();
        topActions.Controls.Add(btnDemo);

        UiFactory.AddGridCell(topBar, topActions, 1, 0, 0);
        scene.AddRow(topBar, 10);

        // Corps 2 colonnes : Luth Tidinit (62%) + Tambour Tbal (38%)
        var stageGrid = UiFactory.MakeGrid(62f, 38f);

        var tidCol = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.Indigo, 0, 0) { Margin = new Padding(0) };
        _tidinitCanvas = new DoubleBufferedPanel
        {
            Height = 215,
            MinimumSize = new Size(0, 215),
            BackColor = SahrawiPalette.IndigoDeep,
            Cursor = Cursors.Hand
        };
        _tidinitCanvas.Paint += PaintTidinitBoard;
        _tidinitCanvas.MouseDown += (_, e) =>
        {
            if (_tidinitCanvas.Width <= 0) return;
            float mx = e.X * (650f / _tidinitCanvas.Width);
            for (int i = 0; i < DakhlaContentCatalog.TidinitNotes.Count; i++)
            {
                float bx = 76 + i * 74;
                if (mx >= bx && mx <= bx + 62)
                {
                    PlayTidinitNote(DakhlaContentCatalog.TidinitNotes[i]);
                    return;
                }
            }
        };
        tidCol.AddRow(_tidinitCanvas, 10);

        var noteBtnGrid = UiFactory.MakeGrid(16.66f, 16.66f, 16.66f, 16.66f, 16.66f, 16.66f);
        for (int i = 0; i < DakhlaContentCatalog.TidinitNotes.Count; i++)
        {
            var note = DakhlaContentCatalog.TidinitNotes[i];
            var nb = UiFactory.MakeFullWidthButton($"{note.Label} [{note.KeyHint}]", SahrawiPalette.IndigoMid, Color.White, 36);
            nb.Margin = new Padding(0);
            nb.Font = new Font("Segoe UI", 8.6f, FontStyle.Bold);
            var nCopy = note;
            nb.Click += (_, _) => PlayTidinitNote(nCopy);
            UiFactory.AddGridCell(noteBtnGrid, nb, i, 0, 6);
        }
        tidCol.AddRow(noteBtnGrid, 0);

        var tbalCol = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.Indigo, 0, 0) { Margin = new Padding(0) };
        _tbalCanvas = new DoubleBufferedPanel
        {
            Height = 215,
            MinimumSize = new Size(0, 215),
            BackColor = SahrawiPalette.IndigoDeep,
            Cursor = Cursors.Hand
        };
        _tbalCanvas.Paint += PaintTbalDrum;
        _tbalCanvas.MouseDown += (_, e) =>
        {
            float dx = e.X - _tbalCanvas.Width / 2f;
            float dy = e.Y - _tbalCanvas.Height / 2f;
            float dist = MathF.Sqrt(dx * dx + dy * dy);
            PlayTbalZone(dist <= 54f ? "doum" : "tak");
        };
        tbalCol.AddRow(_tbalCanvas, 10);

        var drumBtnGrid = UiFactory.MakeGrid(50f, 50f);
        var btnDoum = UiFactory.MakeFullWidthButton("Frappe Doum (J)", SahrawiPalette.IndigoMid, Color.White, 36);
        btnDoum.Margin = new Padding(0);
        btnDoum.Click += (_, _) => PlayTbalZone("doum");

        var btnTak = UiFactory.MakeFullWidthButton("Frappe Tak (K)", SahrawiPalette.IndigoMid, Color.White, 36);
        btnTak.Margin = new Padding(0);
        btnTak.Click += (_, _) => PlayTbalZone("tak");

        UiFactory.AddGridCell(drumBtnGrid, btnDoum, 0, 0, 8);
        UiFactory.AddGridCell(drumBtnGrid, btnTak, 1, 0, 0);
        tbalCol.AddRow(drumBtnGrid, 0);

        UiFactory.AddGridCell(stageGrid, tidCol, 0, 0, 16);
        UiFactory.AddGridCell(stageGrid, tbalCol, 1, 0, 0);
        scene.AddRow(stageGrid, 14);

        // Enregistreur boucle personnelle
        var recRow = UiFactory.MakeFlowRow(0);
        var btnRec = UiFactory.MakeButton(
            _isRecording ? $"■ Arrêter ({_recordedHits.Count} notes)" : "● Enregistrer ma mélodie",
            _isRecording ? SahrawiPalette.Terracotta : SahrawiPalette.IndigoMid, Color.White, 0, 34);
        btnRec.Click += (_, _) =>
        {
            if (!_isRecording) { _recordedHits.Clear(); _recStart = DateTime.UtcNow; _isRecording = true; }
            else _isRecording = false;
            Rebuild();
        };
        recRow.Controls.Add(btnRec);

        var btnReplay = UiFactory.MakeButton($"▶ Réécouter ({_recordedHits.Count})", SahrawiPalette.Amber, Color.White, 0, 34);
        btnReplay.Enabled = _recordedHits.Count > 0 && !_isRecording;
        btnReplay.Click += async (_, _) =>
        {
            var snapshot = _recordedHits.ToList();
            double prevMs = 0;
            foreach (var hit in snapshot)
            {
                int wait = Math.Max(0, (int)(hit.DelayMs - prevMs));
                prevMs = hit.DelayMs;
                if (wait > 0) await Task.Delay(wait);
                if (IsDisposed) return;
                BeginInvoke(() =>
                {
                    if (hit.IsTidinit)
                    {
                        var note = DakhlaContentCatalog.TidinitNotes.FirstOrDefault(n => n.Id == hit.Id);
                        if (note != null) PlayTidinitNote(note, fromDemo: true);
                    }
                    else PlayTbalZone(hit.Id == "DOUM" ? "doum" : "tak", fromDemo: true);
                });
            }
        };
        recRow.Controls.Add(btnReplay);

        recRow.Controls.Add(UiFactory.MakeInlineLabel(
            _state.InstrumentMastered
                ? "✓ Badge « Maître de l’Azawan » débloqué (+120 XP)"
                : "Astuce : passez en mode « Défi Azawan » pour débloquer le badge musical (+120 XP).",
            9.2f, FontStyle.Bold, _state.InstrumentMastered ? Color.LightGreen : Color.LightGray));

        scene.AddRow(recRow, 0);
        AddSection(scene, 0);
    }

    private void BuildChallengePanelContent()
    {
        if (_challengePanel == null) return;
        _challengePanel.SuspendLayout();
        _challengePanel.Controls.Clear();
        _challengePanel.RowStyles.Clear();
        _challengePanel.RowCount = 0;

        var ch = DakhlaContentCatalog.MusicalChallenges.First(c => c.Id == _challengeId);

        var hdrGrid = UiFactory.MakeGrid(52f, 48f);
        UiFactory.AddGridCell(hdrGrid, UiFactory.MakeText($"Défi Azawan · Reproduisez : {ch.Title} ({ch.Subtitle})",
            11f, FontStyle.Bold, SahrawiPalette.Indigo), 0, 0, 12);

        var chFlow = UiFactory.MakeFlowRow(0);
        chFlow.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        foreach (var item in DakhlaContentCatalog.MusicalChallenges)
        {
            bool act = item.Id == ch.Id;
            var cb = UiFactory.MakeButton(item.Title.Split(' ')[1], act ? SahrawiPalette.Indigo : SahrawiPalette.SandSoft,
                act ? Color.White : SahrawiPalette.Indigo, 0, 30);
            string idCopy = item.Id;
            cb.Click += (_, _) => { _challengeId = idCopy; _challengeCursor = 0; _challengeMsg = null; BuildChallengePanelContent(); };
            chFlow.Controls.Add(cb);
        }

        var listenBtn = UiFactory.MakeButton("♪ Modèle", SahrawiPalette.Amber, Color.White, 0, 30);
        listenBtn.Margin = new Padding(0, 0, 0, 6);
        listenBtn.Click += async (_, _) =>
        {
            foreach (var st in ch.Steps)
            {
                if (IsDisposed) return;
                BeginInvoke(() =>
                {
                    if (st == "DOUM") PlayTbalZone("doum", fromDemo: true);
                    else if (st == "TAK") PlayTbalZone("tak", fromDemo: true);
                    else
                    {
                        var n = DakhlaContentCatalog.TidinitNotes.FirstOrDefault(x => x.Id == st);
                        if (n != null) PlayTidinitNote(n, fromDemo: true);
                    }
                });
                await Task.Delay(500);
            }
        };
        chFlow.Controls.Add(listenBtn);

        UiFactory.AddGridCell(hdrGrid, chFlow, 1, 0, 0);
        _challengePanel.AddRow(hdrGrid, 10);

        var stepsFlow = UiFactory.MakeFlowRow(string.IsNullOrEmpty(_challengeMsg) ? 0 : 8);
        for (int i = 0; i < ch.Steps.Count; i++)
        {
            string stepId = ch.Steps[i];
            bool done = i < _challengeCursor;
            bool cur = i == _challengeCursor;
            var lbl = new Label
            {
                Text = $"0{i + 1}. {DakhlaContentCatalog.MusicalStepLabels.GetValueOrDefault(stepId, stepId)}",
                UseMnemonic = false,
                AutoSize = true,
                Padding = new Padding(12, 6, 12, 6),
                Margin = new Padding(0, 0, 8, 6),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.8f, FontStyle.Bold),
                BackColor = done ? Color.FromArgb(236, 253, 245) : cur ? SahrawiPalette.GoldSoft : SahrawiPalette.SandBg,
                ForeColor = done ? SahrawiPalette.Emerald : SahrawiPalette.Indigo,
                BorderStyle = BorderStyle.FixedSingle
            };
            stepsFlow.Controls.Add(lbl);
        }
        _challengePanel.AddRow(stepsFlow, string.IsNullOrEmpty(_challengeMsg) ? 0 : 6);

        if (!string.IsNullOrEmpty(_challengeMsg))
        {
            _challengePanel.AddRow(UiFactory.MakeText(_challengeMsg, 9.5f, FontStyle.Bold,
                _challengeMsg.StartsWith("Bravo") ? SahrawiPalette.Emerald : SahrawiPalette.Amber), 0);
        }

        _challengePanel.ResumeLayout(true);
    }

    private void PlayTidinitNote(TidinitNote note, bool fromDemo = false)
    {
        _audio.PlayTidinitNote(note.FreqHz, _glissandoMode);
        _activeNoteId = note.Id;
        _lastInstrumentLbl = $"{note.Label} · {note.HassaniName}";
        if (_lblLastNote != null) _lblLastNote.Text = "♪ " + _lastInstrumentLbl;
        _tidinitCanvas?.Invalidate();

        if (!fromDemo && _isRecording)
            _recordedHits.Add(new RecordedHit(true, note.Id, (DateTime.UtcNow - _recStart).TotalMilliseconds));

        if (!fromDemo && _tidinitMode == "challenge") AdvanceMusicalChallenge(note.Id);

        _ = Task.Delay(220).ContinueWith(_ =>
        {
            if (!IsDisposed && _activeNoteId == note.Id)
            {
                BeginInvoke(() => { _activeNoteId = null; _tidinitCanvas?.Invalidate(); });
            }
        });
    }

    private void PlayTbalZone(string zone, bool fromDemo = false)
    {
        _audio.PlayTbalHit(zone);
        _activeDrumZone = zone;
        _lastInstrumentLbl = zone == "doum" ? "Tbal · Frappe Doum (grave)" : "Tbal · Frappe Tak (bord)";
        if (_lblLastNote != null) _lblLastNote.Text = "♪ " + _lastInstrumentLbl;
        _tbalCanvas?.Invalidate();

        string inputId = zone == "doum" ? "DOUM" : "TAK";
        if (!fromDemo && _isRecording)
            _recordedHits.Add(new RecordedHit(false, inputId, (DateTime.UtcNow - _recStart).TotalMilliseconds));

        if (!fromDemo && _tidinitMode == "challenge") AdvanceMusicalChallenge(inputId);

        _ = Task.Delay(180).ContinueWith(_ =>
        {
            if (!IsDisposed && _activeDrumZone == zone)
            {
                BeginInvoke(() => { _activeDrumZone = null; _tbalCanvas?.Invalidate(); });
            }
        });
    }

    private void AdvanceMusicalChallenge(string inputId)
    {
        var ch = DakhlaContentCatalog.MusicalChallenges.First(c => c.Id == _challengeId);
        string expected = ch.Steps[_challengeCursor];
        if (inputId == expected)
        {
            _challengeCursor++;
            if (_challengeCursor >= ch.Steps.Count)
            {
                _challengeCursor = 0;
                _challengeMsg = $"Bravo ! Phrase « {ch.Title} » maîtrisée (+120 XP & badge Maître de l’Azawan).";
                if (!_state.InstrumentMastered)
                {
                    _state.InstrumentMastered = true;
                    _audio.PlayVictoryFanfare();
                    _notify("Badge « Maître de l’Azawan » débloqué (+120 XP) !");
                    _onProgressChanged();
                }
            }
            else _challengeMsg = null;
        }
        else
        {
            _challengeCursor = 0;
            _challengeMsg = $"Note attendue : {DakhlaContentCatalog.MusicalStepLabels.GetValueOrDefault(expected, expected)}. Recommencez depuis 01.";
        }
        BuildChallengePanelContent();
    }

    private void PaintTidinitBoard(object? sender, PaintEventArgs e)
    {
        if (_tidinitCanvas == null || _tidinitCanvas.Width <= 0 || _tidinitCanvas.Height <= 0) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.ScaleTransform(_tidinitCanvas.Width / 650f, _tidinitCanvas.Height / 215f);

        using (var wood = new SolidBrush(Color.FromArgb(120, 53, 15)))
        using (var goldRim = new Pen(SahrawiPalette.Gold, 2f))
        {
            g.FillRectangle(wood, 18, 66, 390, 74);
            g.DrawRectangle(goldRim, 18, 66, 390, 74);
        }
        using (var pegBr = new SolidBrush(SahrawiPalette.GoldSoft))
        {
            for (int s = 0; s < 4; s++)
                g.FillEllipse(pegBr, 28, 74 + s * 16, 10, 10);
        }

        using (var bodyBr = new SolidBrush(SahrawiPalette.Amber))
        using (var bodyPen = new Pen(SahrawiPalette.GoldSoft, 2.5f))
        using (var skinBr = new SolidBrush(Color.FromArgb(230, 201, 153)))
        using (var darkBr = new SolidBrush(Color.FromArgb(69, 26, 3)))
        {
            g.FillEllipse(bodyBr, 380, 18, 250, 170);
            g.DrawEllipse(bodyPen, 380, 18, 250, 170);
            g.FillEllipse(skinBr, 398, 32, 214, 142);
            g.FillEllipse(darkBr, 442, 82, 42, 42);
            g.FillRectangle(darkBr, 550, 62, 10, 82);
        }

        int activeStr = _activeNoteId != null
            ? DakhlaContentCatalog.TidinitNotes.FirstOrDefault(n => n.Id == _activeNoteId)?.StringIndex ?? -1
            : -1;
        for (int s = 0; s < 4; s++)
        {
            float sy = 78 + s * 16;
            bool vib = activeStr == s;
            using var p = new Pen(vib ? Color.Yellow : Color.Ivory, vib ? 3.5f : 2f);
            g.DrawLine(p, 40, sy, 555, sy);
        }

        using var fNote = new Font("Segoe UI", 9f, FontStyle.Bold);
        using var fKey = new Font("Consolas", 8.5f, FontStyle.Bold);
        using var goldTxt = new SolidBrush(SahrawiPalette.GoldSoft);
        using var sf = new StringFormat { Alignment = StringAlignment.Center };
        for (int i = 0; i < DakhlaContentCatalog.TidinitNotes.Count; i++)
        {
            var n = DakhlaContentCatalog.TidinitNotes[i];
            float bx = 76 + i * 74;
            bool act = _activeNoteId == n.Id;
            using var zBr = new SolidBrush(Color.FromArgb(act ? 120 : 55, 251, 191, 36));
            using var zPen = new Pen(act ? SahrawiPalette.Gold : Color.FromArgb(80, 255, 255, 255), 1.5f);
            g.FillRectangle(zBr, bx, 54, 62, 98);
            g.DrawRectangle(zPen, bx, 54, 62, 98);
            g.DrawString(n.Label, fNote, goldTxt, bx + 31, 162, sf);
            g.DrawString($"[{n.KeyHint}]", fKey, Brushes.LightSlateGray, bx + 31, 182, sf);
        }
    }

    private void PaintTbalDrum(object? sender, PaintEventArgs e)
    {
        if (_tbalCanvas == null) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float cx = _tbalCanvas.Width / 2f;
        float cy = _tbalCanvas.Height / 2f;

        using var shellBr = new SolidBrush(Color.FromArgb(120, 53, 15));
        using var rimPen = new Pen(SahrawiPalette.Gold, 3f);
        using var takBr = new SolidBrush(_activeDrumZone == "tak" ? SahrawiPalette.GoldSoft : Color.FromArgb(229, 198, 151));
        using var doumBr = new SolidBrush(_activeDrumZone == "doum" ? SahrawiPalette.Gold : Color.FromArgb(212, 170, 116));
        using var innerPen = new Pen(Color.FromArgb(120, 53, 15), 2f);

        g.FillEllipse(shellBr, cx - 96, cy - 96, 192, 192);
        g.DrawEllipse(rimPen, cx - 96, cy - 96, 192, 192);
        g.FillEllipse(takBr, cx - 84, cy - 84, 168, 168);
        g.FillEllipse(doumBr, cx - 52, cy - 52, 104, 104);
        g.DrawEllipse(innerPen, cx - 52, cy - 52, 104, 104);

        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var fD = new Font("Segoe UI", 11f, FontStyle.Bold);
        using var fT = new Font("Consolas", 9f, FontStyle.Bold);
        using var indBr = new SolidBrush(SahrawiPalette.Indigo);
        using var takTxt = new SolidBrush(Color.FromArgb(69, 26, 3));
        g.DrawString("DOUM [J]", fD, indBr, new RectangleF(cx - 52, cy - 20, 104, 40), sf);
        g.DrawString("TAK [K]", fT, takTxt, cx, cy - 68, sf);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _expTimer.Stop();
            _expTimer.Dispose();
            _chronoTimer.Stop();
            _chronoTimer.Dispose();
            _hubAnimTimer.Stop();
            _hubAnimTimer.Dispose();
        }
        base.Dispose(disposing);
    }
}
