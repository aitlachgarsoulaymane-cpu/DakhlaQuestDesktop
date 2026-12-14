using DakhlaQuest.Graphics;

namespace DakhlaQuest.Views;

public sealed class DoubleBufferedPanel : Panel
{
    public DoubleBufferedPanel()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        UpdateStyles();
    }
}

public sealed class SahrawiMotifStrip : Control
{
    private readonly bool _darkTone;

    public SahrawiMotifStrip(bool darkTone = false)
    {
        _darkTone = darkTone;
        DoubleBuffered = true;
        Height = 14;
        Margin = new Padding(0, 0, 0, 10);
        Dock = DockStyle.Top;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        SahrawiArtRenderer.DrawSahrawiMotif(e.Graphics, new Rectangle(4, 1, Math.Max(40, Width - 8), Height - 2), _darkTone);
    }
}

public sealed class BorderedCard : TableLayoutPanel
{
    public Color BorderColor { get; set; }
    public Color? AccentStripe { get; set; }
    public float CornerRadius { get; set; } = 10f;

    public BorderedCard(Color? bg = null, Color? border = null, int padX = 20, int padY = 16)
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        BackColor = bg ?? Color.White;
        BorderColor = border ?? SahrawiPalette.BorderSand;
        ColumnCount = 1;
        ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        RowCount = 0;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Padding = new Padding(padX, padY, padX, padY);
        Margin = new Padding(0, 0, 0, 14);
        Resize += (_, _) => Invalidate();
    }

    public T AddRow<T>(T control, int bottomGap = 8) where T : Control
    {
        control.Margin = new Padding(0, 0, 0, bottomGap);
        if (control is Label && control.AutoSize)
        {
            control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        }
        else if (control is TableLayoutPanel or FlowLayoutPanel or SahrawiMotifStrip or Panel or TextBox)
        {
            control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        }
        int r = RowCount++;
        RowStyles.Add(new RowStyle(SizeType.AutoSize));
        Controls.Add(control, 0, r);
        return control;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        if (BorderColor == BackColor || Width < 8 || Height < 8)
        {
            base.OnPaintBackground(e);
            return;
        }

        Color outerBg = Parent?.BackColor ?? SahrawiPalette.SandBg;
        if (outerBg == Color.Transparent) outerBg = SahrawiPalette.SandBg;
        using var outerBr = new SolidBrush(outerBg);
        e.Graphics.FillRectangle(outerBr, ClientRectangle);

        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        var shadowRect = new RectangleF(1.5f, 3f, Width - 3f, Height - 4f);
        using var shadowPath = SahrawiArtRenderer.CreateRoundedRect(shadowRect, CornerRadius);
        using var shadowBr = new SolidBrush(Color.FromArgb(18, 19, 41, 75));
        e.Graphics.FillPath(shadowBr, shadowPath);

        var cardRect = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 3.5f);
        using var cardPath = SahrawiArtRenderer.CreateRoundedRect(cardRect, CornerRadius);
        using var cardBr = new SolidBrush(BackColor);
        e.Graphics.FillPath(cardBr, cardPath);

        if (AccentStripe.HasValue)
        {
            var prevClip = e.Graphics.Clip;
            e.Graphics.SetClip(cardPath);
            using var accBr = new SolidBrush(AccentStripe.Value);
            e.Graphics.FillRectangle(accBr, 0f, 0f, Width, 4.5f);
            e.Graphics.Clip = prevClip;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (BorderColor == BackColor || Width < 8 || Height < 8) return;
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        var cardRect = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 3.5f);
        using var cardPath = SahrawiArtRenderer.CreateRoundedRect(cardRect, CornerRadius);
        using var pen = new Pen(BorderColor, 1.4f);
        e.Graphics.DrawPath(pen, cardPath);
    }
}

public sealed class SidebarNavItem : Control
{
    public string NavId { get; }
    private string _title;
    private string? _badgeText;
    private bool _active;
    private bool _hovered;

    public SidebarNavItem(string navId, string title, string? badgeText = null)
    {
        NavId = navId;
        _title = title;
        _badgeText = badgeText;
        DoubleBuffered = true;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        Cursor = Cursors.Hand;
        Height = 38;
        Margin = new Padding(0, 1, 0, 1);
    }

    public string Title
    {
        get => _title;
        set { if (_title != value) { _title = value; Invalidate(); } }
    }

    public bool Active
    {
        get => _active;
        set { if (_active != value) { _active = value; Invalidate(); } }
    }

    public string? BadgeText
    {
        get => _badgeText;
        set { if (_badgeText != value) { _badgeText = value; Invalidate(); } }
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        g.Clear(SahrawiPalette.IndigoDeep);

        var pill = new RectangleF(10f, 2f, Math.Max(40f, Width - 20f), Height - 4f);
        if (_active || _hovered)
        {
            Color bg = _active ? Color.FromArgb(30, 58, 95) : Color.FromArgb(20, 44, 78);
            using var path = SahrawiArtRenderer.CreateRoundedRect(pill, 8f);
            using var br = new SolidBrush(bg);
            g.FillPath(br, path);
        }

        if (_active)
        {
            var bar = new RectangleF(10f, 7f, 4f, Height - 14f);
            using var barPath = SahrawiArtRenderer.CreateRoundedRect(bar, 2f);
            using var barBr = new SolidBrush(SahrawiPalette.Gold);
            g.FillPath(barBr, barPath);
        }

        Color iconCol = _active ? SahrawiPalette.GoldSoft : (_hovered ? Color.White : Color.FromArgb(148, 163, 184));
        Color txtCol = _active ? Color.White : (_hovered ? Color.FromArgb(241, 245, 249) : Color.FromArgb(203, 213, 225));

        SahrawiArtRenderer.DrawSidebarIcon(g, new RectangleF(22f, (Height - 18f) / 2f, 18f, 18f), NavId, iconCol);

        var font = UiFactory.GetFont("Segoe UI", 9.3f, _active ? FontStyle.Bold : FontStyle.Regular);
        using var txtBr = new SolidBrush(txtCol);
        float textRight = string.IsNullOrEmpty(_badgeText) ? Width - 16f : Width - 58f;
        var txtRect = new RectangleF(48f, 0f, Math.Max(40f, textRight - 48f), Height);
        using var sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
        g.DrawString(_title, font, txtBr, txtRect, sf);

        if (!string.IsNullOrEmpty(_badgeText))
        {
            var bRect = new RectangleF(Width - 54f, (Height - 20f) / 2f, 36f, 20f);
            using var bPath = SahrawiArtRenderer.CreateRoundedRect(bRect, 10f);
            using var bBr = new SolidBrush(_active ? SahrawiPalette.Gold : Color.FromArgb(30, 58, 95));
            using var bTxtBr = new SolidBrush(_active ? SahrawiPalette.IndigoDeep : Color.FromArgb(203, 213, 225));
            using var sfC = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.FillPath(bBr, bPath);
            g.DrawString(_badgeText, UiFactory.GetFont("Consolas", 7.8f, FontStyle.Bold), bTxtBr, bRect, sfC);
        }
    }
}

public class ScrollablePagePanel : Panel
{
    protected readonly TableLayoutPanel PageStack;
    private int _lastTargetWidth = -1;

    public ScrollablePagePanel()
    {
        AutoScroll = true;
        DoubleBuffered = true;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        BackColor = SahrawiPalette.SandBg;
        Padding = new Padding(20, 16, 20, 28);

        PageStack = new TableLayoutPanel
        {
            Location = new Point(20, 16),
            ColumnCount = 1,
            RowCount = 0,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = SahrawiPalette.SandBg,
            Margin = new Padding(0),
            Padding = new Padding(0, 0, 0, 20)
        };
        PageStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        Controls.Add(PageStack);

        Resize += (_, _) => { if (Visible) SyncPageWidth(); };
        VisibleChanged += (_, _) => { if (Visible) SyncPageWidth(); };
    }

    protected override Point ScrollToControl(Control activeControl) => DisplayRectangle.Location;

    protected void ClearSections()
    {
        PageStack.SuspendLayout();
        while (PageStack.Controls.Count > 0)
        {
            var c = PageStack.Controls[0];
            PageStack.Controls.RemoveAt(0);
            c.Dispose();
        }
        PageStack.RowStyles.Clear();
        PageStack.RowCount = 0;
        _lastTargetWidth = -1;
    }

    protected T AddSection<T>(T control, int bottomGap = 16) where T : Control
    {
        control.Margin = new Padding(0, 0, 0, bottomGap);
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
        int r = PageStack.RowCount++;
        PageStack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        PageStack.Controls.Add(control, 0, r);
        return control;
    }

    protected void FinishLayout(bool resetScroll = false)
    {
        PageStack.ResumeLayout(true);
        if (resetScroll) AutoScrollPosition = new Point(0, 0);
        SyncPageWidth(force: true);
    }

    protected void SyncPageWidth(bool force = false)
    {
        if (ClientSize.Width < 120) return;
        int avail = Math.Max(740, ClientSize.Width - 44);
        int target = Math.Min(1160, avail);
        int left = Math.Max(16, (ClientSize.Width - target) / 2);
        if (!force && _lastTargetWidth == target)
        {
            PageStack.Location = new Point(left, 16 + AutoScrollPosition.Y);
            return;
        }
        _lastTargetWidth = target;
        PageStack.SuspendLayout();
        PageStack.Location = new Point(left, 16 + AutoScrollPosition.Y);
        PageStack.MinimumSize = new Size(target, 0);
        PageStack.MaximumSize = new Size(target, 0);
        PageStack.Width = target;
        PageStack.ResumeLayout(true);
    }
}

public static class UiFactory
{
    private static readonly Dictionary<string, Font> FontCache = new();

    public static Font GetFont(string family, float size, FontStyle style = FontStyle.Regular)
    {
        string key = $"{family}|{size:0.##}|{(int)style}";
        if (!FontCache.TryGetValue(key, out var f))
        {
            f = new Font(family, size, style);
            FontCache[key] = f;
        }
        return f;
    }

    public static Button MakeButton(string text, Color back, Color fore, int minWidth = 0, int minHeight = 36)
    {
        var btn = new Button
        {
            Text = text,
            UseMnemonic = false,
            BackColor = back,
            ForeColor = fore,
            FlatStyle = FlatStyle.Flat,
            Font = GetFont("Segoe UI", 9.2f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(minWidth, minHeight),
            Padding = new Padding(14, 6, 14, 6),
            Margin = new Padding(0, 0, 8, 6),
            TextAlign = ContentAlignment.MiddleCenter
        };
        bool light = back == Color.White
            || back == SahrawiPalette.SandSoft
            || back == SahrawiPalette.SandBg
            || back == Color.FromArgb(236, 253, 245)
            || back == Color.FromArgb(254, 242, 242);
        btn.FlatAppearance.BorderSize = light ? 1 : 0;
        btn.FlatAppearance.BorderColor = SahrawiPalette.BorderSand;
        btn.FlatAppearance.MouseOverBackColor = light
            ? Color.FromArgb(245, 239, 228)
            : ControlPaint.Light(back, 0.14f);
        btn.FlatAppearance.MouseDownBackColor = light
            ? SahrawiPalette.BorderSand
            : ControlPaint.Dark(back, 0.08f);
        return btn;
    }

    public static Button MakeFullWidthButton(string text, Color back, Color fore, int minHeight = 40)
    {
        var btn = MakeButton(text, back, fore, 0, minHeight);
        btn.AutoSize = false;
        btn.Dock = DockStyle.Top;
        btn.Height = minHeight;
        btn.Margin = new Padding(0, 0, 0, 8);
        return btn;
    }

    public static TableLayoutPanel MakeGrid(params float[] colPercents)
    {
        var tbl = new TableLayoutPanel
        {
            ColumnCount = colPercents.Length,
            RowCount = 1,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
            Margin = new Padding(0),
            Padding = new Padding(0),
            BackColor = Color.Transparent
        };
        foreach (float pct in colPercents)
        {
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, pct));
        }
        tbl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        return tbl;
    }

    public static void AddGridCell(TableLayoutPanel grid, Control child, int col, int row = 0, int rightGap = 12, int bottomGap = 0)
    {
        while (grid.RowCount <= row)
        {
            grid.RowCount++;
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }
        child.Margin = new Padding(0, 0, col == grid.ColumnCount - 1 ? 0 : rightGap, bottomGap);
        child.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
        grid.Controls.Add(child, col, row);
    }

    public static Label MakeText(string text, float size, FontStyle style, Color color)
    {
        return new Label
        {
            Text = text,
            UseMnemonic = false,
            RightToLeft = DakhlaQuest.Services.DakhlaI18n.IsAr ? RightToLeft.Yes : RightToLeft.No,
            Font = GetFont("Segoe UI", size, style),
            ForeColor = color,
            AutoSize = true,
            BackColor = Color.Transparent
        };
    }

    public static Label MakeMonoText(string text, float size, FontStyle style, Color color)
    {
        return new Label
        {
            Text = text,
            UseMnemonic = false,
            Font = GetFont("Consolas", size, style),
            ForeColor = color,
            AutoSize = true,
            BackColor = Color.Transparent
        };
    }

    public static BorderedCard MakeGridCard(Color? bg = null, Color? border = null, int pad = 16)
    {
        return new BorderedCard(bg, border, pad, pad)
        {
            Margin = new Padding(0),
            Dock = DockStyle.Fill
        };
    }

    public static Label MakeInlineLabel(string text, float size, FontStyle style, Color color)
    {
        return new Label
        {
            Text = text,
            UseMnemonic = false,
            RightToLeft = DakhlaQuest.Services.DakhlaI18n.IsAr ? RightToLeft.Yes : RightToLeft.No,
            Font = GetFont("Segoe UI", size, style),
            ForeColor = color,
            AutoSize = true,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 6, 8, 4)
        };
    }

    public static FlowLayoutPanel MakeFlowRow(int bottomGap = 6)
    {
        return new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top,
            Margin = new Padding(0, 0, 0, bottomGap),
            Padding = new Padding(0),
            BackColor = Color.Transparent
        };
    }
}
