using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using DakhlaQuest.Graphics;
using DakhlaQuest.Models;
using DakhlaQuest.Services;

namespace DakhlaQuest.Views;

public sealed class BadgeCelebrationForm : Form
{
    private sealed class Particle
    {
        public float Angle, Speed, Size, Spin, Delay, Life, Sway, X, Phase;
        public int Shape, Tint;
    }

    private static readonly Color[] Palette =
    {
        Color.FromArgb(245, 158, 11),
        Color.FromArgb(253, 230, 138),
        Color.FromArgb(34, 211, 238),
        Color.FromArgb(220, 70, 70),
        Color.FromArgb(255, 255, 255),
        Color.FromArgb(56, 189, 248)
    };

    private readonly BadgeDefinition _badge;
    private readonly int _unlocked;
    private readonly int _total;
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 20 };
    private readonly Button _btnContinue;
    private readonly Button _btnView;
    private readonly Particle[] _burst;
    private readonly Particle[] _rain;

    public BadgeCelebrationForm(BadgeDefinition badge, int unlockedCount, int totalCount, Rectangle screenBounds)
    {
        _badge = badge;
        _unlocked = unlockedCount;
        _total = totalCount;

        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        Bounds = screenBounds;
        BackColor = SahrawiPalette.IndigoDeep;
        DoubleBuffered = true;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        KeyPreview = true;
        Opacity = 0;

        var rnd = new Random(11);
        _burst = new Particle[120];
        for (int i = 0; i < _burst.Length; i++)
        {
            _burst[i] = new Particle
            {
                Angle = -MathF.PI * (float)(0.02 + rnd.NextDouble() * 0.96),
                Speed = 200f + (float)rnd.NextDouble() * 560f,
                Size = 4f + (float)rnd.NextDouble() * 6f,
                Spin = ((float)rnd.NextDouble() - 0.5f) * 14f,
                Delay = i < 75 ? 0f : 0.55f,
                Life = 2.4f + (float)rnd.NextDouble() * 1.8f,
                Shape = rnd.Next(4),
                Tint = rnd.Next(Palette.Length),
                Phase = (float)rnd.NextDouble() * 6.28f
            };
        }
        _rain = new Particle[70];
        for (int i = 0; i < _rain.Length; i++)
        {
            _rain[i] = new Particle
            {
                X = (float)rnd.NextDouble(),
                Delay = (float)rnd.NextDouble() * 6f,
                Speed = 70f + (float)rnd.NextDouble() * 90f,
                Sway = 10f + (float)rnd.NextDouble() * 24f,
                Size = 3.5f + (float)rnd.NextDouble() * 4.5f,
                Spin = ((float)rnd.NextDouble() - 0.5f) * 8f,
                Shape = rnd.Next(4),
                Tint = rnd.Next(Palette.Length),
                Phase = (float)rnd.NextDouble() * 6.28f
            };
        }

        _btnContinue = UiFactory.MakeButton(DakhlaI18n.T("cel.continue"), SahrawiPalette.Gold, SahrawiPalette.IndigoDeep, 0, 44);
        _btnContinue.DialogResult = DialogResult.OK;
        _btnView = UiFactory.MakeButton(DakhlaI18n.T("cel.view"), SahrawiPalette.IndigoMid, Color.White, 0, 44);
        _btnView.DialogResult = DialogResult.Yes;
        _btnView.FlatAppearance.BorderSize = 1;
        _btnView.FlatAppearance.BorderColor = Color.FromArgb(120, 253, 230, 138);
        Controls.Add(_btnView);
        Controls.Add(_btnContinue);
        AcceptButton = _btnContinue;
        CancelButton = _btnContinue;

        _timer.Tick += (_, _) =>
        {
            if (Opacity < 0.97) Opacity = Math.Min(0.97, Opacity + 0.12);
            Invalidate();
        };
        Shown += (_, _) =>
        {
            LayoutButtons();
            _timer.Start();
            _btnContinue.Focus();
        };
        Resize += (_, _) => LayoutButtons();
        FormClosed += (_, _) =>
        {
            _timer.Stop();
            _timer.Dispose();
        };
    }

    private (float K, float Top) Metrics()
    {
        float s = DeviceDpi / 96f;
        float k = Math.Min(s, Math.Max(0.6f, ClientSize.Height / 650f));
        float top = Math.Max(16f * k, (ClientSize.Height - 590f * k) / 2f);
        return (k, top);
    }

    private void LayoutButtons()
    {
        var (k, top) = Metrics();
        var s1 = _btnContinue.PreferredSize;
        var s2 = _btnView.PreferredSize;
        int gap = (int)(14 * k);
        int total = s1.Width + gap + s2.Width;
        int x = (ClientSize.Width - total) / 2;
        int y = (int)(top + 544f * k);
        bool rtl = DakhlaI18n.IsAr;
        if (rtl)
        {
            _btnContinue.Location = new Point(x + s2.Width + gap, y);
            _btnView.Location = new Point(x, y);
        }
        else
        {
            _btnContinue.Location = new Point(x, y);
            _btnView.Location = new Point(x + s1.Width + gap, y);
        }
    }

    private static float EaseOutBack(float x)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float u = x - 1f;
        return 1f + c3 * u * u * u + c1 * u * u;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        float W = ClientSize.Width;
        float H = ClientSize.Height;
        if (W < 100f || H < 100f) return;

        float t = (float)_clock.Elapsed.TotalSeconds;
        var (k, top) = Metrics();
        float s = DeviceDpi / 96f;
        bool rtl = DakhlaI18n.IsAr;

        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        using (var bg = new LinearGradientBrush(new PointF(0f, 0f), new PointF(0f, H),
                   Color.FromArgb(7, 16, 36), Color.FromArgb(20, 44, 82)))
            g.FillRectangle(bg, 0f, 0f, W, H);

        float cx = W / 2f;
        float M = 210f * k;
        float medCy = top + 105f * k;

        using (var haloPath = new GraphicsPath())
        {
            float hr = M * 1.9f;
            haloPath.AddEllipse(cx - hr, medCy - hr, hr * 2f, hr * 2f);
            using var halo = new PathGradientBrush(haloPath)
            {
                CenterColor = Color.FromArgb(95, 245, 158, 11),
                SurroundColors = new[] { Color.FromArgb(0, 245, 158, 11) }
            };
            g.FillPath(halo, haloPath);
        }

        SahrawiArtRenderer.DrawSahrawiMotif(g, new Rectangle((int)(40 * s), (int)(16 * s), (int)(W - 80 * s), (int)(14 * s)), true);
        SahrawiArtRenderer.DrawSahrawiMotif(g, new Rectangle((int)(40 * s), (int)(H - 30 * s), (int)(W - 80 * s), (int)(14 * s)), true);

        float pop = Math.Clamp(t / 0.75f, 0f, 1f);
        float sc = EaseOutBack(pop) * (1f + 0.018f * MathF.Sin(t * 3f));
        float rayR = M * 2.1f * Math.Min(1f, pop * 1.2f);
        for (int r = 0; r < 14; r++)
        {
            float a0 = t * 0.25f + r * (MathF.PI * 2f / 14f);
            var pts = new[]
            {
                new PointF(cx, medCy),
                new PointF(cx + MathF.Cos(a0 - 0.075f) * rayR, medCy + MathF.Sin(a0 - 0.075f) * rayR),
                new PointF(cx + MathF.Cos(a0 + 0.075f) * rayR, medCy + MathF.Sin(a0 + 0.075f) * rayR)
            };
            using var rb = new SolidBrush(Color.FromArgb(r % 2 == 0 ? 30 : 18, 253, 230, 138));
            g.FillPolygon(rb, pts);
        }

        var state = g.Save();
        g.TranslateTransform(cx, medCy);
        g.ScaleTransform(sc, sc);
        g.TranslateTransform(-cx, -medCy);
        SahrawiArtRenderer.DrawBadgeMedallion(g, new RectangleF(cx - M / 2f, medCy - M / 2f, M, M), _badge, true, t * 3f);
        g.Restore(state);

        float areaW = Math.Min(W * 0.72f, 780f * k);
        float fk = k / s;
        using var fmt = HomeGfx.Fmt(rtl, StringAlignment.Center, StringAlignment.Near);

        void Say(string text, Font font, Color col, float t0, float y, float h)
        {
            float a = Math.Clamp((t - t0) / 0.45f, 0f, 1f);
            if (a <= 0f) return;
            float slide = (1f - a) * 14f * k;
            using var br = new SolidBrush(Color.FromArgb((int)(255 * a), col));
            g.DrawString(text, font, br, new RectangleF(cx - areaW / 2f, y + slide, areaW, h), fmt);
        }

        Say(DakhlaI18n.T("cel.eye"), UiFactory.GetFont("Segoe UI", 9.6f * fk, FontStyle.Bold), SahrawiPalette.GoldSoft, 0.35f, top + 232f * k, 22f * k);
        Say(DakhlaI18n.T("cel.title"), UiFactory.GetFont("Segoe UI", 31f * fk, FontStyle.Bold), Color.White, 0.5f, top + 252f * k, 52f * k);
        Say(DakhlaI18n.BadgeTitle(_badge), UiFactory.GetFont("Segoe UI", 17f * fk, FontStyle.Bold), SahrawiPalette.Gold, 0.7f, top + 308f * k, 30f * k);
        Say(DakhlaI18n.BadgeDesc(_badge), UiFactory.GetFont("Segoe UI", 10f * fk, FontStyle.Regular), Color.FromArgb(226, 232, 240), 0.9f, top + 342f * k, 38f * k);

        float chipA = Math.Clamp((t - 1.1f) / 0.45f, 0f, 1f);
        if (chipA > 0f)
        {
            string xp = _badge.BonusXp > 0 ? HomeGfx.Ltr($"+{_badge.BonusXp} XP") + "   ·   " : string.Empty;
            string chip = xp + HomeGfx.Ltr(DakhlaI18n.T("cel.count", _unlocked, _total));
            var chipFont = UiFactory.GetFont("Segoe UI", 9.6f * fk, FontStyle.Bold);
            using var chipFmt = HomeGfx.Fmt(rtl, StringAlignment.Center, StringAlignment.Center, false, StringTrimming.EllipsisCharacter);
            float cw = g.MeasureString(chip, chipFont, 10000, chipFmt).Width + 34f * k;
            var cr = new RectangleF(cx - cw / 2f, top + 392f * k, cw, 30f * k);
            using var cp = SahrawiArtRenderer.CreateRoundedRect(cr, cr.Height / 2f);
            using var cf = new SolidBrush(Color.FromArgb((int)(60 * chipA), 253, 230, 138));
            g.FillPath(cf, cp);
            using var cpen = new Pen(Color.FromArgb((int)(190 * chipA), 253, 230, 138), 1.2f);
            g.DrawPath(cpen, cp);
            using var ct = new SolidBrush(Color.FromArgb((int)(255 * chipA), SahrawiPalette.GoldSoft));
            g.DrawString(chip, chipFont, ct, cr, chipFmt);
        }

        float teaTop = top + 436f * k;
        Color[] tea = { Color.FromArgb(124, 54, 14), Color.FromArgb(190, 96, 12), Color.FromArgb(245, 170, 30) };
        for (int i = 0; i < 3; i++)
        {
            float f = Math.Clamp((t - (1.4f + 0.85f * i)) / 0.8f, 0f, 1f);
            float gx = cx + (i - 1) * 78f * k;
            DrawGlass(g, gx, teaTop, k, f, tea[i], t, i);
        }
        Say(DakhlaI18n.T("cel.tea"), UiFactory.GetFont("Segoe UI", 8.8f * fk, FontStyle.Italic), Color.FromArgb(203, 213, 225), 2.6f, teaTop + 58f * k, 34f * k);

        DrawConfetti(g, t, cx, medCy, W, H, k);
    }

    private static void DrawGlass(System.Drawing.Graphics g, float cx, float top, float k, float fill, Color liquid, float t, int idx)
    {
        float wTop = 38f * k;
        float wBot = 28f * k;
        float h = 46f * k;
        var glass = new[]
        {
            new PointF(cx - wTop / 2f, top),
            new PointF(cx + wTop / 2f, top),
            new PointF(cx + wBot / 2f, top + h),
            new PointF(cx - wBot / 2f, top + h)
        };
        using var path = new GraphicsPath();
        path.AddPolygon(glass);

        using (var back = new SolidBrush(Color.FromArgb(40, 255, 255, 255)))
            g.FillPath(back, path);

        if (fill > 0f)
        {
            g.SetClip(path, CombineMode.Intersect);
            float level = top + h - fill * (h - 7f * k);
            using (var lb = new SolidBrush(liquid))
                g.FillRectangle(lb, cx - wTop, level, wTop * 2f, top + h - level + 2f);
            if (fill > 0.55f)
            {
                using var foam = new SolidBrush(Color.FromArgb(170, 255, 248, 232));
                g.FillEllipse(foam, cx - wTop * 0.42f, level - 2.5f * k, wTop * 0.84f, 5f * k);
            }
            g.ResetClip();
        }

        using (var outline = new Pen(Color.FromArgb(215, 255, 255, 255), 1.6f * k))
            g.DrawPath(outline, path);
        using (var rim = new Pen(SahrawiPalette.Gold, 2f * k))
            g.DrawLine(rim, cx - wTop / 2f, top, cx + wTop / 2f, top);

        if (fill >= 0.98f)
        {
            for (int w = 0; w < 2; w++)
            {
                float ox = cx + (w == 0 ? -6f : 6f) * k;
                var pts = new PointF[7];
                for (int p = 0; p < pts.Length; p++)
                {
                    float yy = top - 4f * k - p * 5f * k;
                    float xx = ox + MathF.Sin(t * 2.2f + p * 0.9f + idx + w * 1.7f) * 3.2f * k;
                    pts[p] = new PointF(xx, yy);
                }
                using var sp = new Pen(Color.FromArgb(90, 255, 255, 255), 1.6f * k) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawCurve(sp, pts, 0.5f);
            }
        }
    }

    private void DrawConfetti(System.Drawing.Graphics g, float t, float ox, float oy, float W, float H, float k)
    {
        const float drag = 1.6f;
        const float gravity = 560f;

        foreach (var p in _burst)
        {
            float tt = t - p.Delay;
            if (tt < 0f || tt > p.Life) continue;
            float vx = MathF.Cos(p.Angle) * p.Speed * k;
            float vy = MathF.Sin(p.Angle) * p.Speed * k;
            float k1 = (1f - MathF.Exp(-drag * tt)) / drag;
            float x = ox + vx * k1;
            float y = oy + vy * k1 + 0.5f * gravity * k * tt * tt;
            float fade = Math.Clamp((p.Life - tt) / (p.Life * 0.3f), 0f, 1f);
            DrawPiece(g, x, y, p.Size * k, tt * p.Spin + p.Phase, p.Shape, Palette[p.Tint], (int)(255 * fade));
        }

        foreach (var p in _rain)
        {
            float tt = t - p.Delay - 0.6f;
            if (tt < 0f) continue;
            float span = H + 40f;
            float y = -20f + (tt * p.Speed * k) % span;
            float x = p.X * W + MathF.Sin(tt * 1.3f + p.Phase) * p.Sway * k;
            DrawPiece(g, x, y, p.Size * k, tt * p.Spin + p.Phase, p.Shape, Palette[p.Tint], 200);
        }
    }

    private static void DrawPiece(System.Drawing.Graphics g, float x, float y, float size, float rot, int shape, Color col, int alpha)
    {
        if (alpha <= 4) return;
        float sq = 0.25f + 0.75f * MathF.Abs(MathF.Cos(rot * 1.7f));
        float cr = MathF.Cos(rot);
        float sr = MathF.Sin(rot);
        PointF P(float px, float py) => new PointF(x + (px * sq) * cr - py * sr, y + (px * sq) * sr + py * cr);

        using var br = new SolidBrush(Color.FromArgb(alpha, col));
        switch (shape)
        {
            case 0:
                g.FillPolygon(br, new[] { P(0f, -size), P(size * 0.8f, 0f), P(0f, size), P(-size * 0.8f, 0f) });
                break;
            case 1:
                g.FillPolygon(br, new[] { P(0f, -size), P(size * 0.9f, size * 0.8f), P(-size * 0.9f, size * 0.8f) });
                break;
            case 2:
                g.FillEllipse(br, x - size * 0.55f, y - size * 0.55f, size * 1.1f, size * 1.1f);
                break;
            default:
                g.FillPolygon(br, new[] { P(-size * 0.45f, -size * 1.2f), P(size * 0.45f, -size * 1.2f), P(size * 0.45f, size * 1.2f), P(-size * 0.45f, size * 1.2f) });
                break;
        }
    }
}
