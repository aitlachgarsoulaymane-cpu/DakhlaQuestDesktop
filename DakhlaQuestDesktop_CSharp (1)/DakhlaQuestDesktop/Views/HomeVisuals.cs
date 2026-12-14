using System.Drawing.Drawing2D;
using System.Drawing.Text;
using DakhlaQuest.Graphics;
using DakhlaQuest.Models;
using DakhlaQuest.Services;

namespace DakhlaQuest.Views;

internal static class HomeGfx
{
    public static StringFormat Fmt(
        bool rtl,
        StringAlignment align = StringAlignment.Near,
        StringAlignment line = StringAlignment.Near,
        bool wrap = true,
        StringTrimming trim = StringTrimming.EllipsisWord)
    {
        var f = new StringFormat(StringFormatFlags.LineLimit)
        {
            Alignment = align,
            LineAlignment = line,
            Trimming = trim
        };
        if (!wrap) f.FormatFlags |= StringFormatFlags.NoWrap;
        if (rtl) f.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
        return f;
    }

    public static void FillOutsideRounded(System.Drawing.Graphics g, RectangleF full, GraphicsPath inner, Color bg)
    {
        using var mask = new GraphicsPath(FillMode.Alternate);
        mask.AddRectangle(new RectangleF(full.X - 1f, full.Y - 1f, full.Width + 2f, full.Height + 2f));
        mask.AddPath(inner, false);
        using var br = new SolidBrush(bg);
        g.FillPath(br, mask);
    }

    public static void SoftShadow(System.Drawing.Graphics g, RectangleF card, GraphicsPath cardPath, float radius, float s)
    {
        g.SetClip(cardPath, CombineMode.Exclude);
        for (int k = 0; k < 5; k++)
        {
            var r = card;
            r.Inflate(k * s * 0.5f, k * s * 0.7f);
            r.Offset(0f, 3f * s);
            using var p = SahrawiArtRenderer.CreateRoundedRect(r, radius + k * s);
            using var br = new SolidBrush(Color.FromArgb(Math.Max(4, 17 - k * 3), 11, 28, 54));
            g.FillPath(br, p);
        }
        g.ResetClip();
    }

    public static string Ltr(string s) => DakhlaI18n.IsAr ? "\u202A" + s + "\u202C" : s;

    public static void FillRounded(System.Drawing.Graphics g, RectangleF r, float radius, Color c)
    {
        using var p = SahrawiArtRenderer.CreateRoundedRect(r, radius);
        using var br = new SolidBrush(c);
        g.FillPath(br, p);
    }
}

public sealed class HeroButtonSpec
{
    public string Text { get; init; } = string.Empty;
    public bool Primary { get; init; }
    public Action OnClick { get; init; } = () => { };
}

public sealed class HeroStatSpec
{
    public string Title { get; init; } = string.Empty;
    public string Value { get; init; } = string.Empty;
    public string Sub { get; init; } = string.Empty;
    public Color Accent { get; init; } = Color.White;
    public Action OnClick { get; init; } = () => { };
}

public sealed class HomeHeroBanner : Control
{
    private const int BaseHeight = 470;
    private readonly List<(RectangleF Rect, Action Click)> _hits = new();
    private int _hover = -1;

    public string Eyebrow { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string CaptionTop { get; set; } = string.Empty;
    public string CaptionBottom { get; set; } = string.Empty;
    public SahrawiAvatarConfig? Avatar { get; set; }
    public int ProgressPct { get; set; }
    public List<HeroButtonSpec> Buttons { get; } = new();
    public List<HeroStatSpec> Stats { get; } = new();
    public Func<float> PhaseSource { get; set; } = () => 0f;

    public HomeHeroBanner()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                 | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        TabStop = false;
        BackColor = SahrawiPalette.SandBg;
        Height = (int)(BaseHeight * DeviceDpi / 96f);
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        Height = (int)(BaseHeight * DeviceDpi / 96f);
    }

    private int HitIndex(Point p)
    {
        for (int i = 0; i < _hits.Count; i++)
        {
            if (_hits[i].Rect.Contains((float)p.X, (float)p.Y)) return i;
        }
        return -1;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int idx = HitIndex(e.Location);
        if (idx != _hover)
        {
            _hover = idx;
            Cursor = idx >= 0 ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hover != -1)
        {
            _hover = -1;
            Cursor = Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button != MouseButtons.Left) return;
        int idx = HitIndex(e.Location);
        if (idx < 0) return;
        var act = _hits[idx].Click;
        act();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        float s = DeviceDpi / 96f;
        float W = Width;
        float H = Height;
        if (W < 60f || H < 60f) return;

        bool rtl = DakhlaI18n.IsAr;
        bool compact = W < 900f * s;
        float phase = PhaseSource();

        g.Clear(SahrawiPalette.SandBg);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        _hits.Clear();

        var card = new RectangleF(0f, 0f, W - 1f, H - 10f * s);
        using var cardPath = SahrawiArtRenderer.CreateRoundedRect(card, 18f * s);

        g.SetClip(cardPath, CombineMode.Replace);
        PaintBackdrop(g, card, rtl, compact, phase, s);
        PaintText(g, card, rtl, compact, s);
        PaintStats(g, card, rtl, compact, s);
        g.ResetClip();

        HomeGfx.FillOutsideRounded(g, new RectangleF(0f, 0f, W, H), cardPath, SahrawiPalette.SandBg);
        HomeGfx.SoftShadow(g, card, cardPath, 18f * s, s);
    }

    private static void PaintBackdrop(System.Drawing.Graphics g, RectangleF card, bool rtl, bool compact, float phase, float s)
    {
        float zoom = 1.06f + 0.04f * (0.5f + 0.5f * MathF.Sin(phase * 0.4f));
        float panX = 0.02f * MathF.Cos(phase * 0.3f);
        if (!SahrawiArtRenderer.DrawPhotoCover(g, card, "hero", zoom, panX))
        {
            using var sky = new LinearGradientBrush(
                new PointF(0f, card.Top), new PointF(0f, card.Bottom),
                SahrawiPalette.IndigoDeep, SahrawiPalette.Lagoon);
            g.FillRectangle(sky, card);
            using var sun = new SolidBrush(Color.FromArgb(200, 253, 230, 138));
            g.FillEllipse(sun, card.Width * 0.72f, card.Height * 0.22f, 90f * s, 90f * s);
        }

        using (var side = new LinearGradientBrush(card, Color.Black, Color.Black, 0f))
        {
            Color c0 = Color.FromArgb(compact ? 205 : 232, 8, 20, 42);
            Color c1 = Color.FromArgb(compact ? 185 : 150, 8, 20, 42);
            Color c2 = Color.FromArgb(compact ? 165 : 8, 8, 20, 42);
            var blend = new ColorBlend(3)
            {
                Colors = rtl ? new[] { c2, c1, c0 } : new[] { c0, c1, c2 },
                Positions = new[] { 0f, 0.58f, 1f }
            };
            side.InterpolationColors = blend;
            g.FillRectangle(side, card);
        }

        float by0 = card.Bottom - 200f * s;
        using (var bot = new LinearGradientBrush(
                   new PointF(0f, by0), new PointF(0f, card.Bottom),
                   Color.FromArgb(0, 6, 15, 32), Color.FromArgb(225, 6, 15, 32)))
        {
            g.FillRectangle(bot, card.X, by0, card.Width, card.Bottom - by0);
        }

        for (int i = 0; i < 26; i++)
        {
            float fx = (i * 0.173f + phase * (0.004f + 0.0015f * (i % 4))) % 1f;
            float fy = 0.10f + (i * 0.311f) % 0.72f + 0.012f * MathF.Sin(phase * 0.9f + i);
            float sz = (1.4f + (i % 3) * 0.9f) * s;
            int a = (int)(40f + 55f * (0.5f + 0.5f * MathF.Sin(phase * 1.3f + i * 1.7f)));
            using var br = new SolidBrush(Color.FromArgb(a, 253, 230, 138));
            g.FillEllipse(br, fx * card.Width, fy * card.Height, sz, sz);
        }

        for (int k = 0; k < 2; k++)
        {
            float kx = 0.76f + 0.10f * MathF.Sin(phase * (0.19f + 0.05f * k) + k * 2.1f);
            if (rtl) kx = 1f - kx;
            float ky = 0.15f + k * 0.10f + 0.035f * MathF.Sin(phase * 0.31f + k);
            float ang = 10f * MathF.Sin(phase * 0.37f + k * 1.4f);
            Color col = k == 0 ? Color.FromArgb(238, 245, 158, 11) : Color.FromArgb(228, 14, 165, 200);
            DrawKite(g, kx * card.Width, ky * card.Height, (26f + k * 9f) * s, ang, col);
        }
    }

    private static void DrawKite(System.Drawing.Graphics g, float cx, float cy, float w, float angle, Color c)
    {
        var state = g.Save();
        g.TranslateTransform(cx, cy);
        g.RotateTransform(angle);
        float h = w * 0.55f;
        using (var path = new GraphicsPath())
        {
            path.AddBezier(-w, 0f, -w * 0.55f, -h * 1.5f, w * 0.55f, -h * 1.5f, w, 0f);
            path.AddBezier(w, 0f, w * 0.5f, -h * 0.25f, -w * 0.5f, -h * 0.25f, -w, 0f);
            path.CloseFigure();
            using var br = new SolidBrush(c);
            g.FillPath(br, path);
        }
        using (var pen = new Pen(Color.FromArgb(110, 255, 255, 255), 1f))
        {
            g.DrawLine(pen, -w, 0f, 0f, w * 1.1f);
            g.DrawLine(pen, w, 0f, 0f, w * 1.1f);
            g.DrawLine(pen, 0f, w * 1.1f, 0f, w * 2.8f);
        }
        g.Restore(state);
    }

    private void PaintText(System.Drawing.Graphics g, RectangleF card, bool rtl, bool compact, float s)
    {
        float pad = 32f * s;
        float areaW = compact ? card.Width - 2f * pad : Math.Min(card.Width * 0.60f, 700f * s);
        float areaL = rtl ? card.Width - pad - areaW : pad;

        RectangleF TR(float off, float yy, float w, float h) =>
            new RectangleF(rtl ? areaL + areaW - off - w : areaL + off, yy, w, h);

        float y = 28f * s;

        float av = 56f * s;
        var avRect = TR(0f, y, av, av);
        using (var ring = new SolidBrush(Color.FromArgb(240, 255, 255, 255)))
            g.FillEllipse(ring, avRect);
        using (var goldPen = new Pen(SahrawiPalette.Gold, 2.6f * s))
            g.DrawEllipse(goldPen, avRect.X + 1f, avRect.Y + 1f, avRect.Width - 2f, avRect.Height - 2f);
        SahrawiArtRenderer.DrawSahrawiAvatar(g, avRect.X + av / 2f, avRect.Y + av / 2f, av / 2f - 6f * s, Avatar);

        var eyeFont = UiFactory.GetFont("Segoe UI", 8.6f, FontStyle.Bold);
        using var eyeFmt = HomeGfx.Fmt(rtl, StringAlignment.Center, StringAlignment.Center, false, StringTrimming.EllipsisCharacter);
        float pillX = av + 12f * s;
        float pillMax = Math.Max(60f * s, areaW - pillX);
        float pillW = Math.Min(pillMax, g.MeasureString(Eyebrow, eyeFont, 10000, eyeFmt).Width + 26f * s);
        float pillH = 28f * s;
        var pillRect = TR(pillX, y + (av - pillH) / 2f, pillW, pillH);
        using (var pp = SahrawiArtRenderer.CreateRoundedRect(pillRect, pillH / 2f))
        {
            using var pb = new SolidBrush(Color.FromArgb(70, 255, 255, 255));
            g.FillPath(pb, pp);
            using var pe = new Pen(Color.FromArgb(120, 253, 230, 138), 1f);
            g.DrawPath(pe, pp);
        }
        using (var eb = new SolidBrush(SahrawiPalette.GoldSoft))
            g.DrawString(Eyebrow, eyeFont, eb, pillRect, eyeFmt);
        y += av + 18f * s;

        var titleFont = UiFactory.GetFont("Segoe UI", compact ? 21f : 27f, FontStyle.Bold);
        using var titleFmt = HomeGfx.Fmt(rtl);
        float tH = Math.Min(g.MeasureString(Title, titleFont, (int)areaW, titleFmt).Height, titleFont.GetHeight(g) * 2.15f);
        var titleRect = TR(0f, y, areaW, tH + 2f * s);
        using (var shadowBr = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
        {
            var shRect = titleRect;
            shRect.Offset(1.5f * s, 1.5f * s);
            g.DrawString(Title, titleFont, shadowBr, shRect, titleFmt);
        }
        g.DrawString(Title, titleFont, Brushes.White, titleRect, titleFmt);
        y += tH + 12f * s;

        HomeGfx.FillRounded(g, TR(0f, y, 56f * s, 4f * s), 2f * s, SahrawiPalette.Gold);
        y += 16f * s;

        var subFont = UiFactory.GetFont("Segoe UI", 10.4f, FontStyle.Regular);
        using var subFmt = HomeGfx.Fmt(rtl);
        float sH = Math.Min(g.MeasureString(Subtitle, subFont, (int)areaW, subFmt).Height,
                            subFont.GetHeight(g) * (compact ? 2.1f : 3.1f));
        using (var subBr = new SolidBrush(Color.FromArgb(232, 238, 246)))
            g.DrawString(Subtitle, subFont, subBr, TR(0f, y, areaW, sH + 2f * s), subFmt);
        y += sH + 18f * s;

        var btnFont = UiFactory.GetFont("Segoe UI", 9.2f, FontStyle.Bold);
        using var btnFmt = HomeGfx.Fmt(rtl, StringAlignment.Center, StringAlignment.Center, false, StringTrimming.EllipsisCharacter);
        float bh = 38f * s;
        float gap = 10f * s;
        float bx = 0f;
        float byy = y;
        for (int i = 0; i < Buttons.Count; i++)
        {
            var b = Buttons[i];
            float bw = g.MeasureString(b.Text, btnFont, 10000, btnFmt).Width + 34f * s;
            if (bx > 0f && bx + bw > areaW)
            {
                bx = 0f;
                byy += bh + gap;
            }

            var r = TR(bx, byy, bw, bh);
            _hits.Add((r, b.OnClick));
            bool hov = _hover == i;
            var drawRect = r;
            if (hov) drawRect.Offset(0f, -1.5f * s);

            if (b.Primary)
            {
                HomeGfx.FillRounded(g, new RectangleF(drawRect.X, drawRect.Y + 3f * s, drawRect.Width, drawRect.Height),
                    bh / 2f, Color.FromArgb(70, 0, 0, 0));
                HomeGfx.FillRounded(g, drawRect, bh / 2f,
                    hov ? ControlPaint.Light(SahrawiPalette.Gold, 0.2f) : SahrawiPalette.Gold);
                using var pBr = new SolidBrush(SahrawiPalette.IndigoDeep);
                g.DrawString(b.Text, btnFont, pBr, drawRect, btnFmt);
            }
            else
            {
                using var gp = SahrawiArtRenderer.CreateRoundedRect(drawRect, bh / 2f);
                using var fb = new SolidBrush(Color.FromArgb(hov ? 95 : 52, 255, 255, 255));
                g.FillPath(fb, gp);
                using var bp = new Pen(Color.FromArgb(hov ? 170 : 110, 255, 255, 255), 1.2f);
                g.DrawPath(bp, gp);
                g.DrawString(b.Text, btnFont, Brushes.White, drawRect, btnFmt);
            }

            bx += bw + gap;
        }

        if (!compact)
        {
            float capW = Math.Min(card.Width * 0.36f, 380f * s);
            float capX = rtl ? 28f * s : card.Width - 28f * s - capW;
            float capY = card.Bottom - 18f * s - 78f * s - 54f * s;
            using var capFmt = HomeGfx.Fmt(rtl, StringAlignment.Far, StringAlignment.Near, false, StringTrimming.EllipsisCharacter);
            g.DrawString(CaptionTop, UiFactory.GetFont("Segoe UI", 10.2f, FontStyle.Bold), Brushes.White,
                new RectangleF(capX, capY, capW, 22f * s), capFmt);
            using var goldBr = new SolidBrush(SahrawiPalette.GoldSoft);
            g.DrawString(CaptionBottom, UiFactory.GetFont("Consolas", 8.8f, FontStyle.Bold), goldBr,
                new RectangleF(capX, capY + 22f * s, capW, 18f * s), capFmt);
        }
    }

    private void PaintStats(System.Drawing.Graphics g, RectangleF card, bool rtl, bool compact, float s)
    {
        if (Stats.Count == 0) return;

        float m = 18f * s;
        float sh = 78f * s;
        var strip = new RectangleF(m, card.Bottom - m - sh, card.Width - 2f * m, sh);
        using (var sp = SahrawiArtRenderer.CreateRoundedRect(strip, 14f * s))
        {
            using var fill = new SolidBrush(Color.FromArgb(125, 7, 18, 38));
            g.FillPath(fill, sp);
            using var pen = new Pen(Color.FromArgb(70, 255, 255, 255), 1f);
            g.DrawPath(pen, sp);
        }

        float cellW = strip.Width / Stats.Count;
        var titleFont = UiFactory.GetFont("Segoe UI", 8.4f, FontStyle.Regular);
        var valueFont = UiFactory.GetFont("Consolas", compact ? 12.5f : 14.5f, FontStyle.Bold);
        var subFont = UiFactory.GetFont("Segoe UI", 8.2f, FontStyle.Bold);
        using var fmt = HomeGfx.Fmt(rtl, StringAlignment.Near, StringAlignment.Near, false, StringTrimming.EllipsisCharacter);
        using var titleBr = new SolidBrush(Color.FromArgb(203, 213, 225));
        using var subBr = new SolidBrush(SahrawiPalette.GoldSoft);

        for (int i = 0; i < Stats.Count; i++)
        {
            var st = Stats[i];
            float cx = rtl ? strip.Right - (i + 1) * cellW : strip.X + i * cellW;
            var cell = new RectangleF(cx, strip.Y, cellW, strip.Height);
            _hits.Add((cell, st.OnClick));

            if (_hover == Buttons.Count + i)
            {
                var hr = cell;
                hr.Inflate(-4f * s, -4f * s);
                HomeGfx.FillRounded(g, hr, 10f * s, Color.FromArgb(34, 255, 255, 255));
            }

            if (i > 0)
            {
                float dx = rtl ? cx + cellW : cx;
                using var divPen = new Pen(Color.FromArgb(45, 255, 255, 255), 1f);
                g.DrawLine(divPen, dx, strip.Y + 14f * s, dx, strip.Y + 56f * s);
            }

            float barX = rtl ? cx + cellW - 14f * s - 4f * s : cx + 14f * s;
            HomeGfx.FillRounded(g, new RectangleF(barX, strip.Y + 14f * s, 4f * s, 40f * s), 2f * s, st.Accent);

            float tx = rtl ? cx + 12f * s : cx + 28f * s;
            float tw = Math.Max(20f * s, cellW - 40f * s);
            g.DrawString(st.Title, titleFont, titleBr, new RectangleF(tx, strip.Y + 11f * s, tw, 16f * s), fmt);
            using (var valBr = new SolidBrush(Color.White))
                g.DrawString(st.Value, valueFont, valBr, new RectangleF(tx, strip.Y + 25f * s, tw, 24f * s), fmt);
            g.DrawString(st.Sub, subFont, subBr, new RectangleF(tx, strip.Y + 49f * s, tw, 16f * s), fmt);
        }

        float py = strip.Bottom - 8f * s;
        float px0 = strip.X + 18f * s;
        float pw = strip.Width - 36f * s;
        HomeGfx.FillRounded(g, new RectangleF(px0, py, pw, 3f * s), 1.5f * s, Color.FromArgb(46, 255, 255, 255));
        float fw = pw * Math.Clamp(ProgressPct, 0, 100) / 100f;
        if (fw >= 3f * s)
        {
            float fx = rtl ? px0 + pw - fw : px0;
            HomeGfx.FillRounded(g, new RectangleF(fx, py, fw, 3f * s), 1.5f * s, SahrawiPalette.Gold);
        }
    }
}

public sealed class QuestPhotoTile : Control
{
    private const int BaseHeight = 236;
    private bool _hovering;
    private float _hover;

    public string PhotoKey { get; set; } = "hero";
    public string Badge { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Zone { get; set; } = string.Empty;
    public string ActionText { get; set; } = string.Empty;
    public bool Done { get; set; }
    public Func<float> PhaseSource { get; set; } = () => 0f;
    public Action? OnActivate { get; set; }

    public QuestPhotoTile()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint
                 | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        DoubleBuffered = true;
        TabStop = false;
        BackColor = SahrawiPalette.SandBg;
        Cursor = Cursors.Hand;
        Height = (int)(BaseHeight * DeviceDpi / 96f);
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        Height = (int)(BaseHeight * DeviceDpi / 96f);
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovering = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovering = false; Invalidate(); }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button == MouseButtons.Left) OnActivate?.Invoke();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        float s = DeviceDpi / 96f;
        float W = Width;
        float H = Height;
        if (W < 60f || H < 60f) return;

        bool rtl = DakhlaI18n.IsAr;
        float phase = PhaseSource();
        float target = _hovering ? 1f : 0f;
        _hover += (target - _hover) * 0.28f;
        if (MathF.Abs(_hover - target) < 0.01f) _hover = target;
        float seed = PhotoKey.Length * 1.7f;

        g.Clear(SahrawiPalette.SandBg);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

        var card = new RectangleF(0f, 0f, W - 1f, H - 8f * s);
        using var cardPath = SahrawiArtRenderer.CreateRoundedRect(card, 14f * s);

        g.SetClip(cardPath, CombineMode.Replace);

        float zoom = 1.05f + 0.08f * _hover + 0.015f * MathF.Sin(phase * 0.5f + seed);
        float pan = 0.012f * MathF.Cos(phase * 0.35f + seed);
        if (!SahrawiArtRenderer.DrawPhotoCover(g, card, PhotoKey, zoom, pan))
        {
            using var bg = new LinearGradientBrush(
                new PointF(0f, card.Top), new PointF(0f, card.Bottom),
                SahrawiPalette.IndigoMid, SahrawiPalette.Lagoon);
            g.FillRectangle(bg, card);
        }

        float y0 = card.Top + card.Height * 0.22f;
        using (var bot = new LinearGradientBrush(
                   new PointF(0f, y0), new PointF(0f, card.Bottom),
                   Color.FromArgb(0, 6, 15, 32), Color.FromArgb(238, 6, 15, 32)))
            g.FillRectangle(bot, card.X, y0, card.Width, card.Bottom - y0);
        using (var top = new LinearGradientBrush(
                   new PointF(0f, card.Top), new PointF(0f, card.Top + 64f * s),
                   Color.FromArgb(110, 6, 15, 32), Color.FromArgb(0, 6, 15, 32)))
            g.FillRectangle(top, card.X, card.Top, card.Width, 64f * s);

        float pad = 14f * s;
        float inner = card.Width - 2f * pad;
        RectangleF X(float off, float yy, float w, float h) =>
            new RectangleF(rtl ? card.Width - pad - off - w : pad + off, yy, w, h);

        var badgeFont = UiFactory.GetFont("Consolas", 8.4f, FontStyle.Bold);
        using var badgeFmt = HomeGfx.Fmt(rtl, StringAlignment.Center, StringAlignment.Center, false, StringTrimming.EllipsisCharacter);
        float badgeW = Math.Min(inner, g.MeasureString(Badge, badgeFont, 10000, badgeFmt).Width + 22f * s);
        float badgeH = 24f * s;
        var badgeRect = X(0f, 12f * s, badgeW, badgeH);
        HomeGfx.FillRounded(g, badgeRect, badgeH / 2f, Done ? SahrawiPalette.Emerald : SahrawiPalette.Gold);
        using (var badgeBr = new SolidBrush(Done ? Color.White : SahrawiPalette.IndigoDeep))
            g.DrawString(Badge, badgeFont, badgeBr, badgeRect, badgeFmt);

        float pillH = 30f * s;
        float pillY = card.Bottom - pad - pillH;

        var zoneFont = UiFactory.GetFont("Segoe UI", 8.4f, FontStyle.Bold);
        using var zoneFmt = HomeGfx.Fmt(rtl);
        float zoneH = Math.Min(g.MeasureString(Zone, zoneFont, (int)inner, zoneFmt).Height, zoneFont.GetHeight(g) * 2.1f);
        float zoneY = pillY - 8f * s - zoneH;

        var titleFont = UiFactory.GetFont("Segoe UI", 11.8f, FontStyle.Bold);
        using var titleFmt = HomeGfx.Fmt(rtl);
        float titleH = Math.Min(g.MeasureString(Title, titleFont, (int)inner, titleFmt).Height, titleFont.GetHeight(g) * 2.1f);
        float titleY = zoneY - 4f * s - titleH;

        g.DrawString(Title, titleFont, Brushes.White, X(0f, titleY, inner, titleH + 2f * s), titleFmt);
        using (var zoneBr = new SolidBrush(Color.FromArgb(165, 243, 252)))
            g.DrawString(Zone, zoneFont, zoneBr, X(0f, zoneY, inner, zoneH + 2f * s), zoneFmt);

        var actFont = UiFactory.GetFont("Segoe UI", 9f, FontStyle.Bold);
        using var actFmt = HomeGfx.Fmt(rtl, StringAlignment.Center, StringAlignment.Center, false, StringTrimming.EllipsisCharacter);
        float actW = Math.Min(inner, g.MeasureString(ActionText, actFont, 10000, actFmt).Width + 30f * s);
        var actRect = X(0f, pillY, actW, pillH);
        Color baseCol = Done ? SahrawiPalette.Emerald : SahrawiPalette.Gold;
        HomeGfx.FillRounded(g, actRect, pillH / 2f, _hover > 0.5f ? ControlPaint.Light(baseCol, 0.2f) : baseCol);
        using (var actBr = new SolidBrush(Done ? Color.White : SahrawiPalette.IndigoDeep))
            g.DrawString(ActionText, actFont, actBr, actRect, actFmt);

        g.ResetClip();

        HomeGfx.FillOutsideRounded(g, new RectangleF(0f, 0f, W, H), cardPath, SahrawiPalette.SandBg);
        HomeGfx.SoftShadow(g, card, cardPath, 14f * s, s);

        if (_hover > 0.02f)
        {
            using var hp = new Pen(Color.FromArgb((int)(210 * _hover), 245, 158, 11), 2.4f * s);
            g.DrawPath(hp, cardPath);
        }
    }
}
