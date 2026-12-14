using System.Drawing.Drawing2D;
using System.Drawing.Text;
using DakhlaQuest.Graphics;
using DakhlaQuest.Models;
using DakhlaQuest.Services;

namespace DakhlaQuest.Views;

public sealed class RoadStepSpec
{
    public string Title { get; init; } = string.Empty;
    public string Desc { get; init; } = string.Empty;
    public int Xp { get; init; }
    public BadgeDefinition? Badge { get; init; }
    public bool Done { get; init; }
    public Action OnClick { get; init; } = () => { };
}

public sealed class RoadExtraSpec
{
    public string Text { get; init; } = string.Empty;
    public int Xp { get; init; }
    public bool Done { get; init; }
    public Action OnClick { get; init; } = () => { };
}

public sealed class RewardRoadmap : Control
{
    private const int BaseHeight = 500;
    private readonly List<(RectangleF Rect, Action Click)> _hits = new();
    private int _hover = -1;

    public string Eyebrow { get; set; } = string.Empty;
    public string Heading { get; set; } = string.Empty;
    public string CounterText { get; set; } = string.Empty;
    public string StepWordFormat { get; set; } = "STEP {0}";
    public string NextTagText { get; set; } = string.Empty;
    public string GotText { get; set; } = string.Empty;
    public string MoreText { get; set; } = string.Empty;
    public string CalloutText { get; set; } = string.Empty;
    public string GoText { get; set; } = string.Empty;
    public int NextIndex { get; set; } = -1;
    public Action? NextAction { get; set; }
    public List<RoadStepSpec> Steps { get; } = new();
    public List<RoadExtraSpec> Extras { get; } = new();
    public Func<float> PhaseSource { get; set; } = () => 0f;

    public RewardRoadmap()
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
        if (W < 60f || H < 60f || Steps.Count == 0) return;

        bool rtl = DakhlaI18n.IsAr;
        float phase = PhaseSource();
        float pad = 26f * s;

        g.Clear(SahrawiPalette.SandBg);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        _hits.Clear();

        var card = new RectangleF(0f, 0f, W - 1f, H - 8f * s);
        using var cardPath = SahrawiArtRenderer.CreateRoundedRect(card, 16f * s);

        using (var fill = new SolidBrush(Color.White)) g.FillPath(fill, cardPath);
        g.SetClip(cardPath, CombineMode.Replace);
        using (var stripe = new LinearGradientBrush(card, SahrawiPalette.Gold, SahrawiPalette.Lagoon, 0f))
            g.FillRectangle(stripe, 0f, 0f, W, 4.5f * s);
        PaintHeader(g, W, rtl, pad, s);
        PaintPath(g, W, rtl, pad, s, phase);
        PaintExtras(g, W, rtl, pad, s);
        PaintCallout(g, W, H, rtl, pad, s);
        g.ResetClip();

        HomeGfx.FillOutsideRounded(g, new RectangleF(0f, 0f, W, H), cardPath, SahrawiPalette.SandBg);
        HomeGfx.SoftShadow(g, card, cardPath, 16f * s, s);
        using (var border = new Pen(SahrawiPalette.BorderSand, 1.4f))
            g.DrawPath(border, cardPath);
    }

    private void PaintHeader(System.Drawing.Graphics g, float W, bool rtl, float pad, float s)
    {
        RectangleF R(float off, float y, float w, float h) =>
            new RectangleF(rtl ? W - pad - off - w : pad + off, y, w, h);

        var chipFont = UiFactory.GetFont("Segoe UI", 9.2f, FontStyle.Bold);
        using var chipFmt = HomeGfx.Fmt(rtl, StringAlignment.Center, StringAlignment.Center, false, StringTrimming.EllipsisCharacter);
        float chipW = g.MeasureString(CounterText, chipFont, 10000, chipFmt).Width + 28f * s;
        float chipH = 32f * s;
        var chipRect = R(W - 2f * pad - chipW, 26f * s, chipW, chipH);
        HomeGfx.FillRounded(g, chipRect, chipH / 2f, SahrawiPalette.SandSoft);
        using (var cp = SahrawiArtRenderer.CreateRoundedRect(chipRect, chipH / 2f))
        using (var cpen = new Pen(SahrawiPalette.BorderSand, 1.2f))
            g.DrawPath(cpen, cp);
        using (var cb = new SolidBrush(SahrawiPalette.Indigo))
            g.DrawString(CounterText, chipFont, cb, chipRect, chipFmt);

        float textW = W - 2f * pad - chipW - 16f * s;
        using var f1 = HomeGfx.Fmt(rtl, StringAlignment.Near, StringAlignment.Near, false, StringTrimming.EllipsisCharacter);
        using (var eb = new SolidBrush(SahrawiPalette.Amber))
            g.DrawString(Eyebrow, UiFactory.GetFont("Segoe UI", 9f, FontStyle.Bold), eb, R(0f, 22f * s, textW, 18f * s), f1);
        using (var hb = new SolidBrush(SahrawiPalette.Indigo))
            g.DrawString(Heading, UiFactory.GetFont("Segoe UI", 15f, FontStyle.Bold), hb, R(0f, 40f * s, textW, 30f * s), f1);
    }

    private void PaintPath(System.Drawing.Graphics g, float W, bool rtl, float pad, float s, float phase)
    {
        int n = Steps.Count;
        float colW = (W - 2f * pad) / n;
        float cy = 134f * s;
        float M = 92f * s;

        float CenterX(int i) => rtl ? W - pad - (i + 0.5f) * colW : pad + (i + 0.5f) * colW;

        int lastDone = -1;
        for (int i = 0; i < n; i++) if (Steps[i].Done) lastDone = i;

        using (var track = new Pen(SahrawiPalette.BorderSand, 5f * s) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            g.DrawLine(track, CenterX(0), cy, CenterX(n - 1), cy);

        if (lastDone >= 1)
        {
            using var prog = new Pen(SahrawiPalette.Gold, 5f * s) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLine(prog, CenterX(0), cy, CenterX(lastDone), cy);
        }

        if (NextIndex > 0 && NextIndex < n)
        {
            using var dash = new Pen(SahrawiPalette.Gold, 3.5f * s) { DashStyle = DashStyle.Dash, DashOffset = -phase * 3f };
            g.DrawLine(dash, CenterX(NextIndex - 1), cy, CenterX(NextIndex), cy);
        }

        var tagFont = UiFactory.GetFont("Segoe UI", 7.8f, FontStyle.Bold);
        var titleFont = UiFactory.GetFont("Segoe UI", 10f, FontStyle.Bold);
        var descFont = UiFactory.GetFont("Segoe UI", 8.6f, FontStyle.Regular);
        var xpFont = UiFactory.GetFont("Consolas", 9f, FontStyle.Bold);
        using var tagFmt = HomeGfx.Fmt(rtl, StringAlignment.Center, StringAlignment.Center, false, StringTrimming.EllipsisCharacter);
        using var titleFmt = HomeGfx.Fmt(rtl, StringAlignment.Center, StringAlignment.Near);
        using var descFmt = HomeGfx.Fmt(rtl, StringAlignment.Center, StringAlignment.Near);

        for (int i = 0; i < n; i++)
        {
            var st = Steps[i];
            float cx = CenterX(i);
            bool isNext = i == NextIndex;
            bool hov = _hover == i;
            var colRect = new RectangleF(cx - colW / 2f, cy - M / 2f - 8f * s, colW, 310f * s);
            _hits.Add((colRect, st.OnClick));

            if (st.Done)
            {
                using var glow = new SolidBrush(Color.FromArgb(46, 245, 158, 11));
                g.FillEllipse(glow, cx - M * 0.66f, cy - M * 0.66f, M * 1.32f, M * 1.32f);
            }
            if (isNext)
            {
                float pulse = 0.5f + 0.5f * MathF.Sin(phase * 2.2f);
                float rr = M * 0.60f + 4f * s + 5f * s * pulse;
                using var ring = new Pen(Color.FromArgb((int)(210 - 120 * pulse), 245, 158, 11), 3f * s);
                g.DrawEllipse(ring, cx - rr, cy - rr, rr * 2f, rr * 2f);
            }
            if (hov)
            {
                using var hl = new SolidBrush(Color.FromArgb(22, 19, 41, 75));
                g.FillEllipse(hl, cx - M * 0.62f, cy - M * 0.62f, M * 1.24f, M * 1.24f);
            }

            if (st.Badge != null)
                SahrawiArtRenderer.DrawBadgeMedallion(g, new RectangleF(cx - M / 2f, cy - M / 2f, M, M), st.Badge, st.Done, phase);

            if (st.Done)
            {
                float cr = 11f * s;
                float kx = cx + M * 0.30f;
                float ky = cy - M * 0.34f;
                using (var gb = new SolidBrush(SahrawiPalette.Emerald)) g.FillEllipse(gb, kx - cr, ky - cr, cr * 2f, cr * 2f);
                using (var gp = new Pen(Color.White, 2f * s)) g.DrawEllipse(gp, kx - cr, ky - cr, cr * 2f, cr * 2f);
                using var chk = new Pen(Color.White, 2.2f * s) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                g.DrawLines(chk, new[]
                {
                    new PointF(kx - 4.5f * s, ky + 0.5f * s),
                    new PointF(kx - 1.2f * s, ky + 3.8f * s),
                    new PointF(kx + 4.8f * s, ky - 3.2f * s)
                });
            }

            float tw = colW - 22f * s;
            float tx = cx - tw / 2f;
            float ty = cy + M / 2f + 10f * s;

            string tagText = st.Done ? GotText : isNext ? NextTagText : string.Format(StepWordFormat, i + 1);
            float tagW = Math.Min(tw, g.MeasureString(tagText, tagFont, 10000, tagFmt).Width + 20f * s);
            var tagRect = new RectangleF(cx - tagW / 2f, ty, tagW, 19f * s);
            Color tagBg = st.Done ? Color.FromArgb(220, 252, 231) : isNext ? SahrawiPalette.Gold : SahrawiPalette.SandSoft;
            Color tagFg = st.Done ? SahrawiPalette.Emerald : isNext ? SahrawiPalette.IndigoDeep : SahrawiPalette.SlateText;
            HomeGfx.FillRounded(g, tagRect, 9.5f * s, tagBg);
            using (var tb = new SolidBrush(tagFg)) g.DrawString(tagText, tagFont, tb, tagRect, tagFmt);
            ty += 19f * s + 7f * s;

            float tH = Math.Min(g.MeasureString(st.Title, titleFont, (int)tw, titleFmt).Height, titleFont.GetHeight(g) * 2.1f);
            using (var tBr = new SolidBrush(hov ? SahrawiPalette.Amber : SahrawiPalette.Indigo))
                g.DrawString(st.Title, titleFont, tBr, new RectangleF(tx, ty, tw, tH + 2f * s), titleFmt);
            ty += titleFont.GetHeight(g) * 2.1f + 3f * s;

            float dH = descFont.GetHeight(g) * 3.1f;
            using (var dBr = new SolidBrush(SahrawiPalette.SlateText))
                g.DrawString(st.Desc, descFont, dBr, new RectangleF(tx, ty, tw, dH), descFmt);
            ty += dH + 6f * s;

            string xpText = HomeGfx.Ltr($"+{st.Xp} XP");
            float xpW = g.MeasureString(xpText, xpFont, 10000, tagFmt).Width + 22f * s;
            var xpRect = new RectangleF(cx - xpW / 2f, ty, xpW, 24f * s);
            Color xpCol = st.Done ? SahrawiPalette.Emerald : SahrawiPalette.Amber;
            using (var xpPath = SahrawiArtRenderer.CreateRoundedRect(xpRect, 12f * s))
            {
                using var xb = new SolidBrush(Color.FromArgb(24, xpCol));
                g.FillPath(xb, xpPath);
                using var xp = new Pen(Color.FromArgb(150, xpCol), 1.2f);
                g.DrawPath(xp, xpPath);
            }
            using (var xt = new SolidBrush(xpCol)) g.DrawString(xpText, xpFont, xt, xpRect, tagFmt);
        }
    }

    private void PaintExtras(System.Drawing.Graphics g, float W, bool rtl, float pad, float s)
    {
        if (Extras.Count == 0) return;
        float availW = W - 2f * pad;
        var labelFont = UiFactory.GetFont("Segoe UI", 9f, FontStyle.Bold);
        var chipFont = UiFactory.GetFont("Segoe UI", 8.8f, FontStyle.Bold);
        using var lblFmt = HomeGfx.Fmt(rtl, StringAlignment.Near, StringAlignment.Center, false, StringTrimming.EllipsisCharacter);
        using var chipFmt = HomeGfx.Fmt(rtl, StringAlignment.Center, StringAlignment.Center, false, StringTrimming.EllipsisCharacter);

        RectangleF R(float off, float y, float w, float h) =>
            new RectangleF(rtl ? W - pad - off - w : pad + off, y, w, h);

        float y0 = 346f * s;
        float chipH = 30f * s;
        float gap = 8f * s;
        float labelW = g.MeasureString(MoreText, labelFont, 10000, lblFmt).Width + 14f * s;
        using (var lb = new SolidBrush(SahrawiPalette.Indigo))
            g.DrawString(MoreText, labelFont, lb, R(0f, y0, labelW, chipH), lblFmt);

        float x = labelW;
        float y = y0;
        for (int i = 0; i < Extras.Count; i++)
        {
            var ex = Extras[i];
            string text = (ex.Done ? "✓ " : "") + ex.Text + "  ·  " + HomeGfx.Ltr($"+{ex.Xp} XP");
            float cw = g.MeasureString(text, chipFont, 10000, chipFmt).Width + 26f * s;
            if (x > labelW && x + cw > availW)
            {
                x = 0f;
                y += chipH + gap;
            }

            var r = R(x, y, cw, chipH);
            int hitIdx = Steps.Count + i;
            _hits.Add((r, ex.OnClick));
            bool hov = _hover == hitIdx;
            Color baseCol = ex.Done ? SahrawiPalette.Emerald : SahrawiPalette.Lagoon;
            using (var p = SahrawiArtRenderer.CreateRoundedRect(r, chipH / 2f))
            {
                using var fb = new SolidBrush(Color.FromArgb(hov ? 46 : 22, baseCol));
                g.FillPath(fb, p);
                using var pen = new Pen(Color.FromArgb(hov ? 230 : 140, baseCol), 1.2f);
                g.DrawPath(pen, p);
            }
            using (var tb = new SolidBrush(baseCol)) g.DrawString(text, chipFont, tb, r, chipFmt);
            x += cw + gap;
        }
    }

    private void PaintCallout(System.Drawing.Graphics g, float W, float H, bool rtl, float pad, float s)
    {
        float h = 56f * s;
        float top = H - 8f * s - 18f * s - h;
        var r = new RectangleF(pad, top, W - 2f * pad - 1f, h);
        using (var path = SahrawiArtRenderer.CreateRoundedRect(r, 14f * s))
        {
            Color a = rtl ? SahrawiPalette.IndigoMid : SahrawiPalette.IndigoDeep;
            Color b = rtl ? SahrawiPalette.IndigoDeep : SahrawiPalette.IndigoMid;
            using var gb = new LinearGradientBrush(r, a, b, 0f);
            g.FillPath(gb, path);
        }

        bool hasAction = NextAction != null && NextIndex >= 0;
        float btnH = 36f * s;
        var btnFont = UiFactory.GetFont("Segoe UI", 9.4f, FontStyle.Bold);
        using var btnFmt = HomeGfx.Fmt(rtl, StringAlignment.Center, StringAlignment.Center, false, StringTrimming.EllipsisCharacter);
        float btnW = hasAction ? g.MeasureString(GoText, btnFont, 10000, btnFmt).Width + 40f * s : 0f;

        float textPad = 22f * s;
        float textW = r.Width - 2f * textPad - (hasAction ? btnW + 16f * s : 0f);
        float textX = rtl ? r.Right - textPad - textW : r.X + textPad;
        using var tf = HomeGfx.Fmt(rtl, StringAlignment.Near, StringAlignment.Center);
        g.DrawString(CalloutText, UiFactory.GetFont("Segoe UI", 10.4f, FontStyle.Bold), Brushes.White,
            new RectangleF(textX, r.Y, textW, r.Height), tf);

        if (hasAction)
        {
            float bx = rtl ? r.X + textPad : r.Right - textPad - btnW;
            var br = new RectangleF(bx, r.Y + (r.Height - btnH) / 2f, btnW, btnH);
            int hitIdx = Steps.Count + Extras.Count;
            _hits.Add((br, NextAction!));
            bool hov = _hover == hitIdx;
            HomeGfx.FillRounded(g, br, btnH / 2f, hov ? ControlPaint.Light(SahrawiPalette.Gold, 0.2f) : SahrawiPalette.Gold);
            using var bb = new SolidBrush(SahrawiPalette.IndigoDeep);
            g.DrawString(GoText, btnFont, bb, br, btnFmt);
        }
    }
}
