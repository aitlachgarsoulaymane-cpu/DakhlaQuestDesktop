using System.Drawing.Drawing2D;
using DakhlaQuest.Audio;
using DakhlaQuest.Graphics;
using DakhlaQuest.Models;
using DakhlaQuest.Services;

namespace DakhlaQuest.Views;

public sealed class PeninsulaMapView : ScrollablePagePanel
{
    private sealed record CheckInSpot(
        string Id,
        string NameFr, string NameAr, string NameEn,
        string CatFr, string CatAr, string CatEn,
        string GreetingHassani,
        float XPercent, float YPercent,
        int BaseXp, int HospitalityBonusXp,
        string QrCode)
    {
        public string Name => DakhlaI18n.Current switch { AppLanguage.Ar => NameAr, AppLanguage.En => NameEn, _ => NameFr };
        public string Category => DakhlaI18n.Current switch { AppLanguage.Ar => CatAr, AppLanguage.En => CatEn, _ => CatFr };
    }

    private static readonly List<CheckInSpot> LocalSpots = new()
    {
        new("spot-khaima-tea",
            "Salon de Thé Al-Khaïma", "مقهى الخيمة الصحراوية", "Al-Khaïma Tea Lounge",
            "Hospitalité & Atay", "ضيافة وشاي", "Hospitality & Tea",
            "Marhaba · أتاي تحت الخيمة",
            36f, 70f, 45, 15, "DKL-QR-KHAIMA-01"),
        new("spot-siniya-craft",
            "Coopérative Artisanale Siniya", "تعاونية الصناعة التقليدية", "Siniya Artisan Guild",
            "Artisanat du Sud", "الصناعة التقليدية", "Southern Crafts",
            "Bismillah · مرحبا بالضيف",
            44f, 52f, 45, 15, "DKL-QR-SINIYA-02"),
        new("spot-pk25-cafe",
            "Café Panoramique PK25", "مقهى إطلالة البحيرة PK25", "PK25 Lagoon Cafe",
            "Pause Marine", "استراحة بحرية", "Lagoon Terrace",
            "Tbarkallah · إطلالة البحر",
            58f, 31f, 45, 15, "DKL-QR-PK25-03")
    };

    private readonly DakhlaProgressState _state;
    private readonly HassaniAudioEngine _audio;
    private readonly Action<string> _openStage;
    private readonly Action? _onProgressChanged;
    private readonly Action<string>? _notify;

    private string _filter = "all"; // all | recommended | pending | completed
    private string _selectedStageId;
    private DoubleBufferedPanel _mapCanvas = null!;
    private BorderedCard _sidePanel = null!;

    private bool _walkSimActive;
    private float _walkerX = 38f;
    private float _walkerY = 66f;
    private float _targetWalkerX = 38f;
    private float _targetWalkerY = 66f;
    private readonly System.Windows.Forms.Timer _walkTimer;

    public PeninsulaMapView(
        DakhlaProgressState state,
        HassaniAudioEngine audio,
        Action<string> openStage,
        Action? onProgressChanged = null,
        Action<string>? notify = null)
    {
        _state = state;
        _audio = audio;
        _openStage = openStage;
        _onProgressChanged = onProgressChanged;
        _notify = notify;
        _selectedStageId = string.IsNullOrWhiteSpace(state.ActiveStageId) ? "stage-lagune" : state.ActiveStageId;

        _walkTimer = new System.Windows.Forms.Timer { Interval = 40 };
        _walkTimer.Tick += (_, _) =>
        {
            if (!_walkSimActive) return;
            float dx = _targetWalkerX - _walkerX;
            float dy = _targetWalkerY - _walkerY;
            float d = MathF.Sqrt(dx * dx + dy * dy);
            if (d > 0.35f)
            {
                _walkerX += dx * 0.14f;
                _walkerY += dy * 0.14f;
                _mapCanvas?.Invalidate();
            }
            else if (MathF.Abs(dx) > 0.01f || MathF.Abs(dy) > 0.01f)
            {
                _walkerX = _targetWalkerX;
                _walkerY = _targetWalkerY;
                _mapCanvas?.Invalidate();
                PopulateSidePanel();
            }
        };
        VisibleChanged += (_, _) => _walkTimer.Enabled = Visible && _walkSimActive;

        Rebuild();
    }

    private List<PedagogicalStage> GetVisibleStages()
    {
        var pref = _state.Profile?.PreferredThemes.ToHashSet() ?? new HashSet<InterestTheme>();
        return DakhlaContentCatalog.Stages.Where(st =>
        {
            bool done = _state.StageResults.TryGetValue(st.Id, out var r) && r.Completed;
            return _filter switch
            {
                "recommended" => pref.Count == 0 || pref.Contains(st.Theme),
                "pending" => !done,
                "completed" => done,
                _ => true
            };
        }).ToList();
    }

    private CheckInSpot? FindNearestSpot(out float distPct)
    {
        CheckInSpot? nearest = null;
        distPct = float.MaxValue;
        foreach (var sp in LocalSpots)
        {
            float dx = sp.XPercent - _walkerX;
            float dy = sp.YPercent - _walkerY;
            float d = MathF.Sqrt(dx * dx + dy * dy);
            if (d < distPct)
            {
                distPct = d;
                nearest = sp;
            }
        }
        return nearest;
    }

    public void Rebuild()
    {
        ClearSections();

        var header = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 20, 14);
        var hdrGrid = UiFactory.MakeGrid(42f, 58f);

        var leftHdr = new BorderedCard(Color.White, Color.White, 0, 0) { Margin = new Padding(0) };
        leftHdr.AddRow(UiFactory.MakeText(DakhlaI18n.T("map.eye"), 9f, FontStyle.Bold, SahrawiPalette.Amber), 2);
        leftHdr.AddRow(UiFactory.MakeText(DakhlaI18n.T("map.title"), 15f, FontStyle.Bold, SahrawiPalette.Indigo), 2);
        leftHdr.AddRow(UiFactory.MakeMonoText(DakhlaI18n.T("map.stamps_count", _state.PlaceCheckIns.Count), 8.5f, FontStyle.Bold, SahrawiPalette.Lagoon), 0);

        var filterFlow = UiFactory.MakeFlowRow(0);
        filterFlow.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        foreach (var (fId, lbl) in new[]
                 {
                     ("all", DakhlaI18n.T("map.all")),
                     ("recommended", DakhlaI18n.T("map.rec")),
                     ("pending", DakhlaI18n.T("map.pen")),
                     ("completed", DakhlaI18n.T("map.com"))
                 })
        {
            bool active = _filter == fId;
            var btn = UiFactory.MakeButton(lbl, active ? SahrawiPalette.Indigo : SahrawiPalette.SandSoft,
                active ? Color.White : SahrawiPalette.Indigo, 0, 32);
            string idCopy = fId;
            btn.Click += (_, _) =>
            {
                _filter = idCopy;
                _audio.PlayGentleChime();
                Rebuild();
            };
            filterFlow.Controls.Add(btn);
        }

        var walkBtn = UiFactory.MakeButton(
            (_walkSimActive ? "✓ " : "◎ ") + DakhlaI18n.T("map.sim_btn"),
            _walkSimActive ? SahrawiPalette.Amber : SahrawiPalette.Lagoon,
            Color.White, 0, 32);
        walkBtn.Margin = new Padding(4, 0, 0, 6);
        walkBtn.Click += (_, _) =>
        {
            _walkSimActive = !_walkSimActive;
            _walkTimer.Enabled = _walkSimActive;
            _audio.PlayGentleChime();
            Rebuild();
        };
        filterFlow.Controls.Add(walkBtn);

        UiFactory.AddGridCell(hdrGrid, leftHdr, 0, 0, 12);
        UiFactory.AddGridCell(hdrGrid, filterFlow, 1, 0, 0);
        header.AddRow(hdrGrid, 0);
        AddSection(header, 14);

        var bodyGrid = UiFactory.MakeGrid(62f, 38f);

        _mapCanvas = new DoubleBufferedPanel
        {
            MinimumSize = new Size(540, 520),
            Dock = DockStyle.Fill,
            Cursor = Cursors.Hand
        };
        _mapCanvas.Paint += PaintMap;
        _mapCanvas.MouseClick += MapCanvas_MouseClick;

        _sidePanel = UiFactory.MakeGridCard(Color.White, SahrawiPalette.BorderSand, 20);
        PopulateSidePanel();

        UiFactory.AddGridCell(bodyGrid, _mapCanvas, 0, 0, 16);
        UiFactory.AddGridCell(bodyGrid, _sidePanel, 1, 0, 0);
        AddSection(bodyGrid, 0);

        FinishLayout(resetScroll: true);
    }

    private void PopulateSidePanel()
    {
        _sidePanel.SuspendLayout();
        _sidePanel.Controls.Clear();
        _sidePanel.RowStyles.Clear();
        _sidePanel.RowCount = 0;

        var st = DakhlaContentCatalog.Stages.FirstOrDefault(s => s.Id == _selectedStageId) ?? DakhlaContentCatalog.Stages[0];
        bool done = _state.StageResults.TryGetValue(st.Id, out var res) && res.Completed;
        bool preferred = _state.Profile?.PreferredThemes.Contains(st.Theme) ?? false;
        var stBadge = DakhlaContentCatalog.Badges.FirstOrDefault(b => b.Code == st.BadgeCode);
        string badgeTitle = stBadge != null ? DakhlaI18n.BadgeTitle(stBadge) : st.BadgeTitle;
        var facts = DakhlaI18n.StageKeyFacts(st);

        // Proximity QR hospitality radar card when walker mode active or near a spot
        var nearestSpot = FindNearestSpot(out float nearDist);
        if (nearestSpot != null && (_walkSimActive || nearDist <= 22f))
        {
            bool stamped = _state.PlaceCheckIns.Any(c => c.PlaceId == nearestSpot.Id);
            var radarCard = new BorderedCard(
                stamped ? Color.FromArgb(236, 253, 245) : Color.FromArgb(255, 251, 235),
                stamped ? SahrawiPalette.Emerald : SahrawiPalette.Gold, 12, 10)
            { Margin = new Padding(0, 0, 0, 12) };
            radarCard.AddRow(UiFactory.MakeText(DakhlaI18n.T("map.radar_near", nearestSpot.Name), 9f, FontStyle.Bold, SahrawiPalette.Indigo), 2);
            radarCard.AddRow(UiFactory.MakeText($"{nearestSpot.Category} · {nearestSpot.GreetingHassani}", 8.4f, FontStyle.Regular, SahrawiPalette.SlateText), 6);

            var spotCopy = nearestSpot;
            var qrBtn = UiFactory.MakeFullWidthButton(
                DakhlaI18n.T(stamped ? "map.qr_done" : "map.qr_btn"),
                stamped ? SahrawiPalette.Emerald : SahrawiPalette.Amber, Color.White, 34);
            qrBtn.Margin = new Padding(0);
            qrBtn.Click += (_, _) => OpenQrCheckInDialog(spotCopy);
            radarCard.AddRow(qrBtn, 0);
            _sidePanel.AddRow(radarCard, 12);
        }

        _sidePanel.AddRow(UiFactory.MakeText(DakhlaI18n.T("map.spot_header", st.Order, DakhlaI18n.ThemeLabel(st.Theme)),
            9f, FontStyle.Bold, SahrawiPalette.Amber), 2);
        _sidePanel.AddRow(UiFactory.MakeMonoText(st.MapPoint.Gps, 9.5f, FontStyle.Bold, SahrawiPalette.Lagoon), 8);
        _sidePanel.AddRow(UiFactory.MakeText(DakhlaI18n.StageTitle(st), 14.5f, FontStyle.Bold, SahrawiPalette.Indigo), 2);
        _sidePanel.AddRow(UiFactory.MakeText(DakhlaI18n.StageZoneLabel(st), 9.8f, FontStyle.Bold, SahrawiPalette.Lagoon), 10);
        _sidePanel.AddRow(UiFactory.MakeText(DakhlaI18n.StageSummary(st), 9.4f, FontStyle.Regular, SahrawiPalette.SlateText), 14);

        var factsGrid = UiFactory.MakeGrid(33.33f, 33.33f, 33.33f);
        for (int i = 0; i < facts.Count; i++)
        {
            var fact = facts[i];
            var fc = UiFactory.MakeGridCard(SahrawiPalette.SandBg, SahrawiPalette.BorderSand, 10);
            fc.AddRow(UiFactory.MakeText(fact.Label, 8f, FontStyle.Regular, SahrawiPalette.SlateText), 2);
            fc.AddRow(UiFactory.MakeMonoText(fact.Value, 9.8f, FontStyle.Bold, SahrawiPalette.Indigo), 0);
            UiFactory.AddGridCell(factsGrid, fc, i, 0, 8);
        }
        _sidePanel.AddRow(factsGrid, 14);

        _sidePanel.AddRow(UiFactory.MakeText(
            DakhlaI18n.T(preferred ? "map.pref_yes" : "map.pref_no"),
            9f, FontStyle.Bold, SahrawiPalette.SlateText), 6);
        _sidePanel.AddRow(UiFactory.MakeMonoText(
            done ? DakhlaI18n.T("map.done_xp", res!.ScoreEarned) : DakhlaI18n.T("map.reward_xp", st.XpReward, badgeTitle),
            9f, FontStyle.Bold, done ? SahrawiPalette.Emerald : SahrawiPalette.Amber), 14);

        var openBtn = UiFactory.MakeFullWidthButton(
            DakhlaI18n.T(done ? "map.review_stage" : "map.open_stage"),
            SahrawiPalette.Lagoon, Color.White, 42);
        openBtn.Click += (_, _) => _openStage(st.Id);
        _sidePanel.AddRow(openBtn, 0);

        _sidePanel.ResumeLayout(true);
    }

    private void MapCanvas_MouseClick(object? sender, MouseEventArgs e)
    {
        // Check local check-in spots first if near pointer
        foreach (var sp in LocalSpots)
        {
            float sx = (sp.XPercent / 100f) * _mapCanvas.Width;
            float sy = (sp.YPercent / 100f) * _mapCanvas.Height;
            float dist = MathF.Sqrt((e.X - sx) * (e.X - sx) + (e.Y - sy) * (e.Y - sy));
            if (dist <= 18f)
            {
                _targetWalkerX = sp.XPercent;
                _targetWalkerY = sp.YPercent;
                _walkerX = sp.XPercent;
                _walkerY = sp.YPercent;
                _audio.PlayGentleChime();
                OpenQrCheckInDialog(sp);
                return;
            }
        }

        var visible = GetVisibleStages();
        foreach (var st in visible)
        {
            float px = (st.MapPoint.XPercent / 100f) * _mapCanvas.Width;
            float py = (st.MapPoint.YPercent / 100f) * _mapCanvas.Height;
            var hitRect = new RectangleF(px - 72, py - 22, 144, 44);
            if (hitRect.Contains(e.Location))
            {
                _selectedStageId = st.Id;
                _state.ActiveStageId = st.Id;
                if (_walkSimActive)
                {
                    _targetWalkerX = st.MapPoint.XPercent;
                    _targetWalkerY = st.MapPoint.YPercent;
                }
                _audio.PlayGentleChime();
                PopulateSidePanel();
                _mapCanvas.Invalidate();
                return;
            }
        }

        if (_walkSimActive && _mapCanvas.Width > 0 && _mapCanvas.Height > 0)
        {
            _targetWalkerX = Math.Clamp((e.X / (float)_mapCanvas.Width) * 100f, 8f, 92f);
            _targetWalkerY = Math.Clamp((e.Y / (float)_mapCanvas.Height) * 100f, 8f, 92f);
            _audio.PlayGentleChime();
            PopulateSidePanel();
            _mapCanvas.Invalidate();
        }
    }

    private void OpenQrCheckInDialog(CheckInSpot spot)
    {
        bool already = _state.PlaceCheckIns.Any(c => c.PlaceId == spot.Id);
        using var dlg = new Form
        {
            Text = spot.Name,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            StartPosition = FormStartPosition.CenterParent,
            ClientSize = new Size(440, 395),
            BackColor = SahrawiPalette.SandBg
        };

        var card = new BorderedCard(Color.White, SahrawiPalette.Gold, 22, 18)
        {
            Dock = DockStyle.Fill,
            AccentStripe = SahrawiPalette.Amber
        };

        card.AddRow(UiFactory.MakeText(spot.Category.ToUpperInvariant(), 8.6f, FontStyle.Bold, SahrawiPalette.Amber), 2);
        card.AddRow(UiFactory.MakeText(spot.Name, 14f, FontStyle.Bold, SahrawiPalette.Indigo), 4);
        card.AddRow(UiFactory.MakeText(spot.GreetingHassani, 9.6f, FontStyle.Bold, SahrawiPalette.Lagoon), 10);

        var qrBox = new DoubleBufferedPanel
        {
            Size = new Size(140, 140),
            MinimumSize = new Size(140, 140),
            BackColor = Color.White,
            Anchor = AnchorStyles.None
        };
        qrBox.Paint += (_, pe) =>
        {
            var g = pe.Graphics;
            g.Clear(Color.White);
            using var pen = new Pen(SahrawiPalette.Indigo, 2f);
            g.DrawRectangle(pen, 2, 2, qrBox.Width - 5, qrBox.Height - 5);
            int cell = 11;
            int hashSeed = spot.QrCode.GetHashCode();
            var rng = new Random(hashSeed);
            using var darkBr = new SolidBrush(SahrawiPalette.IndigoDeep);
            for (int r = 0; r < 10; r++)
            {
                for (int c = 0; c < 10; c++)
                {
                    bool corner = (r < 3 && c < 3) || (r < 3 && c >= 7) || (r >= 7 && c < 3);
                    if (corner || rng.Next(100) < 48)
                    {
                        g.FillRectangle(darkBr, 15 + c * cell, 15 + r * cell, cell - 1, cell - 1);
                    }
                }
            }
        };
        card.AddRow(qrBox, 8);
        card.AddRow(UiFactory.MakeMonoText(spot.QrCode, 9f, FontStyle.Bold, SahrawiPalette.SlateText), 12);

        int rewardTotal = spot.BaseXp + spot.HospitalityBonusXp;
        var scanBtn = UiFactory.MakeFullWidthButton(
            already ? DakhlaI18n.T("map.qr_done") : $"{DakhlaI18n.T("map.qr_btn")} (+{spot.HospitalityBonusXp} XP)",
            already ? SahrawiPalette.Emerald : SahrawiPalette.Amber, Color.White, 40);
        scanBtn.Enabled = !already;
        scanBtn.Click += (_, _) =>
        {
            if (_state.PlaceCheckIns.All(c => c.PlaceId != spot.Id))
            {
                _state.PlaceCheckIns.Add(new PlaceCheckInRecord
                {
                    PlaceId = spot.Id,
                    PlaceName = spot.Name,
                    CategoryLabel = spot.Category,
                    XpEarned = rewardTotal,
                    CheckedInAt = DateTime.UtcNow.ToString("O"),
                    StampCode = spot.QrCode
                });
                _audio.PlayVictoryFanfare();
                _onProgressChanged?.Invoke();
                _notify?.Invoke($"{spot.Name} (+{rewardTotal} XP)");
            }
            dlg.DialogResult = DialogResult.OK;
            dlg.Close();
        };
        card.AddRow(scanBtn, 6);

        var closeBtn = UiFactory.MakeFullWidthButton(DakhlaI18n.T("souk.close"), SahrawiPalette.SandSoft, SahrawiPalette.Indigo, 34);
        closeBtn.Click += (_, _) => dlg.Close();
        card.AddRow(closeBtn, 0);

        dlg.Controls.Add(card);
        dlg.ShowDialog(this);
        PopulateSidePanel();
        _mapCanvas?.Invalidate();
    }

    private void PaintMap(object? sender, PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float w = _mapCanvas.Width;
        float h = _mapCanvas.Height;
        float sx = w / 800f;
        float sy = h / 520f;

        using (var ocean = new LinearGradientBrush(new PointF(0, 0), new PointF(w, h),
                   Color.FromArgb(14, 77, 122), Color.FromArgb(22, 104, 158)))
            g.FillRectangle(ocean, 0, 0, w, h);

        using (var swellPen = new Pen(Color.FromArgb(110, 124, 196, 224), 1.8f))
        {
            foreach (float hy in new[] { 120f, 270f, 410f })
                g.DrawBezier(swellPen, 30 * sx, hy * sy, 90 * sx, (hy - 18) * sy, 160 * sx, (hy + 18) * sy, 230 * sx, hy * sy);
        }

        using (var lagPath = new GraphicsPath())
        {
            lagPath.AddBezier(270 * sx, 465 * sy, 315 * sx, 350 * sy, 390 * sx, 190 * sy, 520 * sx, 72 * sy);
            lagPath.AddBezier(520 * sx, 72 * sy, 610 * sx, 62 * sy, 625 * sx, 165 * sy, 565 * sx, 260 * sy);
            lagPath.AddBezier(565 * sx, 260 * sy, 520 * sx, 335 * sy, 470 * sx, 415 * sy, 435 * sx, 485 * sy);
            lagPath.CloseFigure();
            using var lagBrush = new LinearGradientBrush(new PointF(260 * sx, 70 * sy), new PointF(610 * sx, 480 * sy),
                Color.FromArgb(91, 182, 201), Color.FromArgb(42, 140, 166));
            g.FillPath(lagBrush, lagPath);
        }

        using (var contPath = new GraphicsPath())
        {
            contPath.AddLines(new[]
            {
                new PointF(800 * sx, 0),
                new PointF(800 * sx, 520 * sy),
                new PointF(420 * sx, 520 * sy),
                new PointF(565 * sx, 270 * sy),
                new PointF(615 * sx, 115 * sy),
                new PointF(495 * sx, 74 * sy),
                new PointF(485 * sx, 0)
            });
            contPath.CloseFigure();
            using var sandBrush = new LinearGradientBrush(new PointF(420 * sx, 0), new PointF(800 * sx, 520 * sy),
                Color.FromArgb(245, 235, 214), Color.FromArgb(230, 213, 180));
            g.FillPath(sandBrush, contPath);
            using var shorePen = new Pen(Color.FromArgb(201, 180, 142), 1.8f);
            g.DrawPath(shorePen, contPath);
        }

        using (var penPath = new GraphicsPath())
        {
            penPath.AddLines(new[]
            {
                new PointF(485 * sx, 0),
                new PointF(430 * sx, 60 * sy),
                new PointF(315 * sx, 245 * sy),
                new PointF(250 * sx, 395 * sy),
                new PointF(275 * sx, 428 * sy),
                new PointF(355 * sx, 305 * sy),
                new PointF(478 * sx, 96 * sy),
                new PointF(545 * sx, 0)
            });
            penPath.CloseFigure();
            using var penBrush = new SolidBrush(Color.FromArgb(243, 231, 207));
            using var penRim = new Pen(Color.FromArgb(196, 174, 132), 1.8f);
            g.FillPath(penBrush, penPath);
            g.DrawPath(penRim, penPath);
        }

        var txPrev = g.Transform;
        g.TranslateTransform(465 * sx, 215 * sy);
        g.RotateTransform(-28f);
        using (var islBrush = new SolidBrush(Color.FromArgb(235, 217, 181)))
            g.FillEllipse(islBrush, -22 * sx, -8 * sy, 44 * sx, 16 * sy);
        g.Transform = txPrev;

        using (var gridPen = new Pen(Color.FromArgb(40, 255, 255, 255), 1f) { DashStyle = DashStyle.Dash })
        {
            g.DrawLine(gridPen, 0, h / 2f, w, h / 2f);
            g.DrawLine(gridPen, w / 2f, 0, w / 2f, h);
        }

        using var fMapH = new Font("Segoe UI", 9.5f, FontStyle.Bold);
        using var fMapSub = new Font("Segoe UI", 8.5f, FontStyle.Regular);
        using var bSky1 = new SolidBrush(Color.FromArgb(224, 242, 254));
        using var bSky2 = new SolidBrush(Color.FromArgb(186, 230, 253));
        using var bSah = new SolidBrush(Color.FromArgb(87, 75, 54));
        string atlTitle = DakhlaI18n.Current switch { AppLanguage.Ar => "المحيط الأطلسي", AppLanguage.En => "ATLANTIC OCEAN", _ => "OCÉAN ATLANTIQUE" };
        string atlSub = DakhlaI18n.Current switch { AppLanguage.Ar => "واجهة الأمواج والركوب", AppLanguage.En => "Ocean swell & surf coast", _ => "Façade houle & surf" };
        string sahTitle = DakhlaI18n.Current switch { AppLanguage.Ar => "الصحراء الأطلسية", AppLanguage.En => "ATLANTIC SAHARA", _ => "SAHARA ATLANTIQUE" };
        string bayTitle = DakhlaI18n.Current switch { AppLanguage.Ar => "خليج الداخلة", AppLanguage.En => "DAKHLA BAY", _ => "BAIE DE DAKHLA" };

        g.DrawString(atlTitle, fMapH, bSky1, 28 * sx, 28 * sy);
        g.DrawString(atlSub, fMapSub, bSky2, 28 * sx, 48 * sy);
        g.DrawString(sahTitle, fMapH, bSah, 520 * sx, 300 * sy);
        g.DrawString(bayTitle, fMapH, Brushes.LightCyan, 312 * sx, 285 * sy);

        using (var roseFill = new SolidBrush(Color.FromArgb(225, 255, 255, 255)))
        using (var roseTxt = new SolidBrush(SahrawiPalette.Indigo))
        using (var roseArrow = new Pen(SahrawiPalette.Lagoon, 2f))
        using (var fN = new Font("Consolas", 9f, FontStyle.Bold))
        {
            g.FillEllipse(roseFill, w - 68, 20, 44, 44);
            g.DrawString("N", fN, roseTxt, w - 52, 23);
            g.DrawLine(roseArrow, w - 46, 39, w - 46, 56);
        }

        var visible = GetVisibleStages();
        if (visible.Count > 1)
        {
            using var routePen = new Pen(Color.FromArgb(180, 255, 255, 255), 2f) { DashStyle = DashStyle.Dash };
            g.DrawLines(routePen, visible.Select(s => new PointF((s.MapPoint.XPercent / 100f) * w, (s.MapPoint.YPercent / 100f) * h)).ToArray());
        }

        // Local Tea & Artisan QR Check-In pins
        using var qrPinBr = new SolidBrush(SahrawiPalette.Amber);
        using var qrDoneBr = new SolidBrush(SahrawiPalette.Emerald);
        using var qrPinRim = new Pen(Color.White, 2f);
        using var fQr = new Font("Consolas", 7.8f, FontStyle.Bold);
        foreach (var sp in LocalSpots)
        {
            float px = (sp.XPercent / 100f) * w;
            float py = (sp.YPercent / 100f) * h;
            bool stamped = _state.PlaceCheckIns.Any(c => c.PlaceId == sp.Id);
            g.FillEllipse(stamped ? qrDoneBr : qrPinBr, px - 10, py - 10, 20, 20);
            g.DrawEllipse(qrPinRim, px - 10, py - 10, 20, 20);
            g.DrawString(stamped ? "✓" : "QR", fQr, Brushes.White, px - (stamped ? 4 : 7), py - 6);
        }

        using var fMarker = new Font("Segoe UI", 8.3f, FontStyle.Bold);
        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        foreach (var st in visible)
        {
            float px = (st.MapPoint.XPercent / 100f) * w;
            float py = (st.MapPoint.YPercent / 100f) * h;
            bool selected = st.Id == _selectedStageId;
            bool done = _state.StageResults.TryGetValue(st.Id, out var r) && r.Completed;

            string lbl = $"0{st.Order} · {DakhlaI18n.StageZoneLabel(st).Split('&')[0].Trim()}" + (done ? " ✓" : "");
            var pill = new RectangleF(px - 74, py - 18, 148, 36);
            using var path = SahrawiArtRenderer.CreateRoundedRect(pill, 8f);
            Color fill = selected ? SahrawiPalette.Indigo : done ? SahrawiPalette.Emerald : Color.White;
            Color text = selected || done ? Color.White : SahrawiPalette.Indigo;
            Color rim = selected ? Color.White : done ? Color.FromArgb(167, 243, 208) : SahrawiPalette.Lagoon;

            using var fb = new SolidBrush(fill);
            using var rp = new Pen(rim, selected ? 2.5f : 1.5f);
            using var tb = new SolidBrush(text);
            g.FillPath(fb, path);
            g.DrawPath(rp, path);
            g.DrawString(lbl, fMarker, tb, pill, sf);
        }

        // Virtual Walker marker + line to nearest QR spot when active
        if (_walkSimActive)
        {
            float wx = (_walkerX / 100f) * w;
            float wy = (_walkerY / 100f) * h;
            var near = FindNearestSpot(out float nearDist);
            if (near != null && nearDist <= 28f)
            {
                using var linkPen = new Pen(SahrawiPalette.GoldSoft, 2f) { DashStyle = DashStyle.Dot };
                g.DrawLine(linkPen, wx, wy, (near.XPercent / 100f) * w, (near.YPercent / 100f) * h);
            }
            using var haloBr = new SolidBrush(Color.FromArgb(75, 245, 158, 11));
            g.FillEllipse(haloBr, wx - 16, wy - 16, 32, 32);
            SahrawiArtRenderer.DrawSahrawiAvatar(g, wx, wy, 12, _state.Profile?.Avatar);
        }

        using var borderPen = new Pen(SahrawiPalette.BorderSand, 1.5f);
        g.DrawRectangle(borderPen, 0, 0, w - 1, h - 1);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _walkTimer.Stop();
            _walkTimer.Dispose();
        }
        base.Dispose(disposing);
    }
}
