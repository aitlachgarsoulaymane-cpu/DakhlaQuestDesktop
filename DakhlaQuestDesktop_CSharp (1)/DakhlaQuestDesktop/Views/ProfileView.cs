using DakhlaQuest.Audio;
using DakhlaQuest.Graphics;
using DakhlaQuest.Models;
using DakhlaQuest.Services;

namespace DakhlaQuest.Views;

public sealed class ProfileView : ScrollablePagePanel
{
    private readonly DakhlaProgressState _state;
    private readonly HassaniAudioEngine _audio;
    private readonly Action _onSaved;
    private readonly Action<string> _notify;

    private TextBox _txtPseudo = null!;
    private TextBox _txtCity = null!;
    private TravelStyle _style;
    private readonly HashSet<InterestTheme> _selectedThemes = new();
    private SahrawiAvatarConfig _avatar = new();
    private DoubleBufferedPanel _avatarPreview = null!;
    private Label _previewNameLbl = null!;
    private Label _previewCityLbl = null!;
    private Label _statusBannerTitle = null!;
    private Label _statusBannerLbl = null!;
    private BorderedCard _statusBannerCard = null!;
    private Button _btnSaveProfile = null!;

    private readonly Dictionary<InterestTheme, (BorderedCard Card, Label Title)> _themeCards = new();
    private readonly Dictionary<TravelStyle, (BorderedCard Card, Label Title, Label Hint)> _styleCards = new();

    public ProfileView(
        DakhlaProgressState state,
        HassaniAudioEngine audio,
        Action onSaved,
        Action<string> notify)
    {
        _state = state;
        _audio = audio;
        _onSaved = onSaved;
        _notify = notify;
        Rebuild();
    }

    public void Rebuild()
    {
        ClearSections();
        _themeCards.Clear();
        _styleCards.Clear();

        _style = _state.Profile?.TravelStyle ?? TravelStyle.Equilibre;
        _avatar = _state.Profile?.Avatar.Clone() ?? new SahrawiAvatarConfig();
        _selectedThemes.Clear();
        foreach (var t in _state.Profile?.PreferredThemes ?? new List<InterestTheme> { InterestTheme.Lagune, InterestTheme.Patrimoine })
            _selectedThemes.Add(t);

        bool hasProfile = _state.Profile != null;

        var headerCard = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 22, 16)
        {
            AccentStripe = SahrawiPalette.Indigo
        };
        var hGrid = UiFactory.MakeGrid(70f, 30f);

        var hLeft = new BorderedCard(Color.White, Color.White, 0, 0) { Margin = new Padding(0) };
        hLeft.AddRow(UiFactory.MakeText(DakhlaI18n.T("prof.eye"), 8.6f, FontStyle.Bold, SahrawiPalette.Amber), 2);
        hLeft.AddRow(UiFactory.MakeText(DakhlaI18n.T("prof.title"), 16f, FontStyle.Bold, SahrawiPalette.Indigo), 4);
        hLeft.AddRow(UiFactory.MakeText(DakhlaI18n.T("prof.sub"), 9.4f, FontStyle.Regular, SahrawiPalette.SlateText), 0);

        _statusBannerCard = new BorderedCard(
            hasProfile ? Color.FromArgb(236, 253, 245) : Color.FromArgb(255, 247, 237),
            hasProfile ? Color.FromArgb(167, 243, 208) : Color.FromArgb(253, 213, 177),
            14, 12)
        { Margin = new Padding(0), Dock = DockStyle.Fill };
        _statusBannerTitle = _statusBannerCard.AddRow(UiFactory.MakeText(
            DakhlaI18n.T(hasProfile ? "prof.status_on" : "prof.status_off"),
            9.5f, FontStyle.Bold,
            hasProfile ? SahrawiPalette.Emerald : SahrawiPalette.Amber), 2);
        _statusBannerLbl = _statusBannerCard.AddRow(UiFactory.MakeText(
            DakhlaI18n.T(hasProfile ? "prof.status_on_sub" : "prof.status_off_sub"),
            8.8f, FontStyle.Regular, SahrawiPalette.Indigo), 0);

        UiFactory.AddGridCell(hGrid, hLeft, 0, 0, 16);
        UiFactory.AddGridCell(hGrid, _statusBannerCard, 1, 0, 0);
        headerCard.AddRow(hGrid, 0);
        AddSection(headerCard, 14);

        var mainSplit = UiFactory.MakeGrid(42f, 58f);

        var leftCard = UiFactory.MakeGridCard(Color.White, SahrawiPalette.BorderSand, 18);
        leftCard.AccentStripe = SahrawiPalette.Gold;

        var previewBox = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.IndigoMid, 16, 16)
        {
            Margin = new Padding(0, 0, 0, 14)
        };
        var avWrap = new Panel { Height = 144, Dock = DockStyle.Top, BackColor = SahrawiPalette.Indigo };
        _avatarPreview = new DoubleBufferedPanel { Size = new Size(136, 136), BackColor = SahrawiPalette.Indigo };
        _avatarPreview.Paint += (_, e) =>
            SahrawiArtRenderer.DrawSahrawiAvatar(e.Graphics, 68, 68, 62, _avatar);
        avWrap.Resize += (_, _) => _avatarPreview.Location = new Point(Math.Max(0, (avWrap.Width - _avatarPreview.Width) / 2), 4);
        avWrap.Controls.Add(_avatarPreview);
        previewBox.AddRow(avWrap, 8);

        string initName = string.IsNullOrWhiteSpace(_state.Profile?.Pseudonyme) ? DakhlaI18n.T("prof.default_name") : _state.Profile!.Pseudonyme;
        string initCity = string.IsNullOrWhiteSpace(_state.Profile?.OriginCity) ? "Casablanca" : _state.Profile!.OriginCity;

        _previewNameLbl = previewBox.AddRow(UiFactory.MakeText(initName, 12.5f, FontStyle.Bold, Color.White), 2);
        _previewNameLbl.TextAlign = ContentAlignment.MiddleCenter;
        _previewCityLbl = previewBox.AddRow(UiFactory.MakeText(DakhlaI18n.T("prof.origin_prefix", initCity), 9f, FontStyle.Regular, SahrawiPalette.GoldSoft), 0);
        _previewCityLbl.TextAlign = ContentAlignment.MiddleCenter;
        leftCard.AddRow(previewBox, 12);

        var studioHdr = UiFactory.MakeGrid(68f, 32f);
        UiFactory.AddGridCell(studioHdr, UiFactory.MakeText(DakhlaI18n.T("prof.avatar_hdr"), 10.5f, FontStyle.Bold, SahrawiPalette.Indigo), 0, 0, 6);
        var btnRandom = UiFactory.MakeButton(DakhlaI18n.T("prof.random"), SahrawiPalette.SandSoft, SahrawiPalette.Indigo, 0, 28);
        btnRandom.Font = UiFactory.GetFont("Segoe UI", 8.2f, FontStyle.Bold);
        btnRandom.Padding = new Padding(8, 2, 8, 2);
        btnRandom.Margin = new Padding(0);
        btnRandom.Anchor = AnchorStyles.Right;
        btnRandom.Click += (_, _) =>
        {
            RandomizeAvatar();
            RefreshAvatarButtons(leftCard);
            _avatarPreview.Invalidate();
            _audio.PlayGentleChime();
        };
        UiFactory.AddGridCell(studioHdr, btnRandom, 1, 0, 0);
        leftCard.AddRow(studioHdr, 10);

        void AddOptionRow(string title, (string Val, string Lbl)[] opts, Func<string> getter, Action<string> setter)
        {
            var rGrid = UiFactory.MakeGrid(26f, 74f);
            rGrid.Margin = new Padding(0, 0, 0, 4);
            var tLbl = UiFactory.MakeText(title, 8.8f, FontStyle.Bold, SahrawiPalette.SlateText);
            tLbl.Padding = new Padding(0, 5, 0, 0);
            UiFactory.AddGridCell(rGrid, tLbl, 0, 0, 6);

            var flow = UiFactory.MakeFlowRow(0);
            foreach (var (val, lbl) in opts)
            {
                bool active = getter() == val;
                var btn = UiFactory.MakeButton(lbl, active ? SahrawiPalette.Indigo : SahrawiPalette.SandBg,
                    active ? Color.White : SahrawiPalette.Indigo, 0, 28);
                btn.Font = UiFactory.GetFont("Segoe UI", 8.3f, FontStyle.Bold);
                btn.Padding = new Padding(9, 3, 9, 3);
                btn.Margin = new Padding(0, 0, 5, 4);
                string vCopy = val;
                btn.Click += (_, _) =>
                {
                    setter(vCopy);
                    _audio.PlayGentleChime();
                    RefreshAvatarButtons(leftCard);
                    _avatarPreview.Invalidate();
                };
                btn.Tag = (getter, vCopy);
                flow.Controls.Add(btn);
            }
            UiFactory.AddGridCell(rGrid, flow, 1, 0, 0);
            leftCard.AddRow(rGrid, 4);
        }

        AddOptionRow(DakhlaI18n.T("prof.tenue"), new[] { ("deraa", DakhlaI18n.T("prof.opt.deraa")), ("melhfa", DakhlaI18n.T("prof.opt.melhfa")) },
            () => _avatar.OutfitStyle, v => _avatar.OutfitStyle = v);
        AddOptionRow(DakhlaI18n.T("prof.tissu"), new[] { ("indigo", DakhlaI18n.T("prof.opt.indigo")), ("sable", DakhlaI18n.T("prof.opt.sable")), ("turquoise", DakhlaI18n.T("prof.opt.turquoise")), ("bordeaux", DakhlaI18n.T("prof.opt.bordeaux")) },
            () => _avatar.FabricColor, v => _avatar.FabricColor = v);
        AddOptionRow(DakhlaI18n.T("prof.coiffe"), new[] { ("cheche", DakhlaI18n.T("prof.opt.cheche")), ("couronne", DakhlaI18n.T("prof.opt.couronne")), ("none", DakhlaI18n.T("prof.opt.none")) },
            () => _avatar.Headwear, v => _avatar.Headwear = v);
        AddOptionRow(DakhlaI18n.T("prof.objet"), new[] { ("theiere", DakhlaI18n.T("prof.opt.theiere")), ("tidinit", DakhlaI18n.T("prof.opt.tidinit")), ("kitesurf", DakhlaI18n.T("prof.opt.kitesurf")), ("boussole", DakhlaI18n.T("prof.opt.boussole")) },
            () => _avatar.Accessory, v => _avatar.Accessory = v);
        AddOptionRow(DakhlaI18n.T("prof.teint"), new[] { ("light", DakhlaI18n.T("prof.opt.light")), ("medium", DakhlaI18n.T("prof.opt.medium")), ("warm", DakhlaI18n.T("prof.opt.warm")), ("deep", DakhlaI18n.T("prof.opt.deep")) },
            () => _avatar.SkinTone, v => _avatar.SkinTone = v);
        AddOptionRow(DakhlaI18n.T("prof.decor"), new[] { ("lagune", DakhlaI18n.T("prof.opt.lagune")), ("dune", DakhlaI18n.T("prof.opt.dune")), ("nuit", DakhlaI18n.T("prof.opt.nuit")) },
            () => _avatar.BackgroundTone, v => _avatar.BackgroundTone = v);

        var rightCard = UiFactory.MakeGridCard(Color.White, SahrawiPalette.BorderSand, 22);
        rightCard.AccentStripe = SahrawiPalette.Lagoon;

        rightCard.AddRow(UiFactory.MakeText(DakhlaI18n.T("prof.step1"), 11f, FontStyle.Bold, SahrawiPalette.Indigo), 8);
        var idGrid = UiFactory.MakeGrid(52f, 48f);

        var pBox = new BorderedCard(SahrawiPalette.SandBg, SahrawiPalette.BorderSand, 12, 10) { Margin = new Padding(0) };
        pBox.AddRow(UiFactory.MakeText(DakhlaI18n.T("prof.pseudo"), 8.8f, FontStyle.Bold, SahrawiPalette.Indigo), 4);
        _txtPseudo = new TextBox
        {
            Text = _state.Profile?.Pseudonyme ?? string.Empty,
            Font = UiFactory.GetFont("Segoe UI", 10.5f),
            PlaceholderText = "Tariq_Dakhla",
            BorderStyle = BorderStyle.FixedSingle,
            Anchor = AnchorStyles.Left | AnchorStyles.Right
        };
        _txtPseudo.TextChanged += (_, _) =>
        {
            _previewNameLbl.Text = string.IsNullOrWhiteSpace(_txtPseudo.Text) ? DakhlaI18n.T("prof.default_name") : _txtPseudo.Text.Trim();
        };
        pBox.AddRow(_txtPseudo, 0);

        var cBox = new BorderedCard(SahrawiPalette.SandBg, SahrawiPalette.BorderSand, 12, 10) { Margin = new Padding(0) };
        cBox.AddRow(UiFactory.MakeText(DakhlaI18n.T("prof.city"), 8.8f, FontStyle.Bold, SahrawiPalette.Indigo), 4);
        _txtCity = new TextBox
        {
            Text = _state.Profile?.OriginCity ?? "Casablanca",
            Font = UiFactory.GetFont("Segoe UI", 10.5f),
            BorderStyle = BorderStyle.FixedSingle,
            Anchor = AnchorStyles.Left | AnchorStyles.Right
        };
        _txtCity.TextChanged += (_, _) =>
        {
            string c = string.IsNullOrWhiteSpace(_txtCity.Text) ? "Maroc" : _txtCity.Text.Trim();
            _previewCityLbl.Text = DakhlaI18n.T("prof.origin_prefix", c);
        };
        cBox.AddRow(_txtCity, 0);

        UiFactory.AddGridCell(idGrid, pBox, 0, 0, 12);
        UiFactory.AddGridCell(idGrid, cBox, 1, 0, 0);
        rightCard.AddRow(idGrid, 18);

        rightCard.AddRow(UiFactory.MakeText(DakhlaI18n.T("prof.step2"), 11f, FontStyle.Bold, SahrawiPalette.Indigo), 8);
        var themesGrid = UiFactory.MakeGrid(50f, 50f);

        var themeShort = new Dictionary<InterestTheme, (string Title, string Hint, Color Stripe)>
        {
            [InterestTheme.Lagune] = (DakhlaI18n.ThemeLabel(InterestTheme.Lagune), DakhlaI18n.T("prof.theme.lagune_h"), SahrawiPalette.Lagoon),
            [InterestTheme.Biodiversite] = (DakhlaI18n.ThemeLabel(InterestTheme.Biodiversite), DakhlaI18n.T("prof.theme.biodiv_h"), SahrawiPalette.Emerald),
            [InterestTheme.Patrimoine] = (DakhlaI18n.ThemeLabel(InterestTheme.Patrimoine), DakhlaI18n.T("prof.theme.patr_h"), SahrawiPalette.Amber),
            [InterestTheme.Littoral] = (DakhlaI18n.ThemeLabel(InterestTheme.Littoral), DakhlaI18n.T("prof.theme.litt_h"), SahrawiPalette.Gold)
        };

        int ti = 0;
        foreach (var theme in Enum.GetValues<InterestTheme>())
        {
            var info = themeShort[theme];
            bool sel = _selectedThemes.Contains(theme);
            var tCard = new BorderedCard(
                sel ? Color.FromArgb(240, 249, 255) : SahrawiPalette.SandBg,
                sel ? SahrawiPalette.Indigo : SahrawiPalette.BorderSand,
                14, 10)
            {
                Cursor = Cursors.Hand,
                AccentStripe = sel ? info.Stripe : SahrawiPalette.BorderSand
            };
            var lblT = tCard.AddRow(UiFactory.MakeText((sel ? "✓ " : "○ ") + info.Title, 9.6f, FontStyle.Bold, SahrawiPalette.Indigo), 2);
            var lblH = tCard.AddRow(UiFactory.MakeText(info.Hint, 8.4f, FontStyle.Regular, SahrawiPalette.SlateText), 0);

            InterestTheme copy = theme;
            void ToggleTheme(object? s, EventArgs e)
            {
                if (_selectedThemes.Contains(copy))
                {
                    if (_selectedThemes.Count > 1) _selectedThemes.Remove(copy);
                }
                else
                {
                    _selectedThemes.Add(copy);
                }
                _audio.PlayGentleChime();
                UpdateThemeCards(themeShort);
            }
            tCard.Click += ToggleTheme;
            lblT.Click += ToggleTheme;
            lblH.Click += ToggleTheme;
            lblT.Cursor = Cursors.Hand;
            lblH.Cursor = Cursors.Hand;

            _themeCards[theme] = (tCard, lblT);
            UiFactory.AddGridCell(themesGrid, tCard, ti % 2, ti / 2, ti % 2 == 0 ? 10 : 0, 10);
            ti++;
        }
        rightCard.AddRow(themesGrid, 14);

        rightCard.AddRow(UiFactory.MakeText(DakhlaI18n.T("prof.step3"), 11f, FontStyle.Bold, SahrawiPalette.Indigo), 8);
        var styleGrid = UiFactory.MakeGrid(50f, 50f);
        var styleShort = new Dictionary<TravelStyle, (string Title, string Hint)>
        {
            [TravelStyle.Sportif] = (DakhlaI18n.StyleLabel(TravelStyle.Sportif), DakhlaI18n.T("prof.style.sport_h")),
            [TravelStyle.Naturaliste] = (DakhlaI18n.StyleLabel(TravelStyle.Naturaliste), DakhlaI18n.T("prof.style.nat_h")),
            [TravelStyle.Culturel] = (DakhlaI18n.StyleLabel(TravelStyle.Culturel), DakhlaI18n.T("prof.style.cult_h")),
            [TravelStyle.Equilibre] = (DakhlaI18n.StyleLabel(TravelStyle.Equilibre), DakhlaI18n.T("prof.style.eq_h"))
        };

        int si = 0;
        foreach (var st in Enum.GetValues<TravelStyle>())
        {
            var info = styleShort[st];
            bool sel = _style == st;
            var sCard = new BorderedCard(
                sel ? SahrawiPalette.Indigo : SahrawiPalette.SandBg,
                sel ? SahrawiPalette.Indigo : SahrawiPalette.BorderSand,
                14, 10)
            {
                Cursor = Cursors.Hand
            };
            var sTitle = sCard.AddRow(UiFactory.MakeText(info.Title, 9.6f, FontStyle.Bold, sel ? Color.White : SahrawiPalette.Indigo), 2);
            var sHint = sCard.AddRow(UiFactory.MakeText(info.Hint, 8.3f, FontStyle.Regular, sel ? SahrawiPalette.GoldSoft : SahrawiPalette.SlateText), 0);

            TravelStyle copy = st;
            void PickStyle(object? s, EventArgs e)
            {
                _style = copy;
                _audio.PlayGentleChime();
                UpdateStyleCards();
            }
            sCard.Click += PickStyle;
            sTitle.Click += PickStyle;
            sHint.Click += PickStyle;
            sTitle.Cursor = Cursors.Hand;
            sHint.Cursor = Cursors.Hand;

            _styleCards[st] = (sCard, sTitle, sHint);
            UiFactory.AddGridCell(styleGrid, sCard, si % 2, si / 2, si % 2 == 0 ? 10 : 0, 10);
            si++;
        }
        rightCard.AddRow(styleGrid, 14);

        _btnSaveProfile = UiFactory.MakeFullWidthButton(
            DakhlaI18n.T(hasProfile ? "prof.update_btn" : "prof.save_btn_bonus"),
            SahrawiPalette.Amber, Color.White, 44);
        _btnSaveProfile.Font = UiFactory.GetFont("Segoe UI", 10.2f, FontStyle.Bold);
        _btnSaveProfile.Click += (_, _) => SaveProfile();
        rightCard.AddRow(_btnSaveProfile, 0);

        UiFactory.AddGridCell(mainSplit, leftCard, 0, 0, 16);
        UiFactory.AddGridCell(mainSplit, rightCard, 1, 0, 0);
        AddSection(mainSplit, 0);

        FinishLayout(resetScroll: true);
    }

    private void UpdateThemeCards(Dictionary<InterestTheme, (string Title, string Hint, Color Stripe)> meta)
    {
        foreach (var (theme, entry) in _themeCards)
        {
            bool sel = _selectedThemes.Contains(theme);
            var info = meta[theme];
            entry.Card.BackColor = sel ? Color.FromArgb(240, 249, 255) : SahrawiPalette.SandBg;
            entry.Card.BorderColor = sel ? SahrawiPalette.Indigo : SahrawiPalette.BorderSand;
            entry.Card.AccentStripe = sel ? info.Stripe : SahrawiPalette.BorderSand;
            entry.Title.Text = (sel ? "✓ " : "○ ") + info.Title;
            entry.Card.Invalidate();
        }
    }

    private void UpdateStyleCards()
    {
        foreach (var (st, entry) in _styleCards)
        {
            bool sel = _style == st;
            entry.Card.BackColor = sel ? SahrawiPalette.Indigo : SahrawiPalette.SandBg;
            entry.Card.BorderColor = sel ? SahrawiPalette.Indigo : SahrawiPalette.BorderSand;
            entry.Title.ForeColor = sel ? Color.White : SahrawiPalette.Indigo;
            entry.Hint.ForeColor = sel ? SahrawiPalette.GoldSoft : SahrawiPalette.SlateText;
            entry.Card.Invalidate();
        }
    }

    private void RandomizeAvatar()
    {
        var rng = Random.Shared;
        string[] outfits = { "deraa", "melhfa" };
        string[] fabrics = { "indigo", "sable", "turquoise", "bordeaux" };
        string[] heads = { "cheche", "couronne", "none" };
        string[] accs = { "theiere", "tidinit", "kitesurf", "boussole" };
        string[] skins = { "light", "medium", "warm", "deep" };
        string[] bgs = { "lagune", "dune", "nuit" };

        _avatar.OutfitStyle = outfits[rng.Next(outfits.Length)];
        _avatar.FabricColor = fabrics[rng.Next(fabrics.Length)];
        _avatar.Headwear = heads[rng.Next(heads.Length)];
        _avatar.Accessory = accs[rng.Next(accs.Length)];
        _avatar.SkinTone = skins[rng.Next(skins.Length)];
        _avatar.BackgroundTone = bgs[rng.Next(bgs.Length)];
    }

    private static void RefreshAvatarButtons(Control container)
    {
        foreach (Control c in container.Controls)
        {
            if (c is Button btn && btn.Tag is (Func<string> getVal, string targetVal))
            {
                bool active = getVal() == targetVal;
                btn.BackColor = active ? SahrawiPalette.Indigo : SahrawiPalette.SandBg;
                btn.ForeColor = active ? Color.White : SahrawiPalette.Indigo;
            }
            else if (c.HasChildren)
            {
                RefreshAvatarButtons(c);
            }
        }
    }

    private void SaveProfile()
    {
        string? err = DakhlaStateEngine.ValidatePseudonyme(_txtPseudo.Text);
        if (err != null)
        {
            _notify(err);
            return;
        }

        var selectedThemes = _selectedThemes.Count > 0
            ? _selectedThemes.ToList()
            : new List<InterestTheme> { InterestTheme.Lagune };

        string now = DateTime.UtcNow.ToString("O");
        _state.Profile = new VisitorProfile
        {
            Id = _state.Profile?.Id ?? Guid.NewGuid().ToString("N")[..8],
            Pseudonyme = _txtPseudo.Text.Trim(),
            OriginCity = string.IsNullOrWhiteSpace(_txtCity.Text) ? "Dakhla" : _txtCity.Text.Trim(),
            PreferredThemes = selectedThemes,
            TravelStyle = _style,
            Avatar = _avatar.Clone(),
            CreatedAt = _state.Profile?.CreatedAt ?? now,
            UpdatedAt = now
        };
        _statusBannerCard.BackColor = Color.FromArgb(236, 253, 245);
        _statusBannerCard.BorderColor = Color.FromArgb(167, 243, 208);
        _statusBannerTitle.Text = DakhlaI18n.T("prof.status_on");
        _statusBannerTitle.ForeColor = SahrawiPalette.Emerald;
        _statusBannerLbl.Text = DakhlaI18n.T("prof.status_on_sub");
        _statusBannerCard.Invalidate();
        _btnSaveProfile.Text = DakhlaI18n.T("prof.update_btn");
        _audio.PlayVictoryFanfare();
        _notify(DakhlaI18n.T("prof.saved_toast", _state.Profile.Pseudonyme));
        _onSaved();
    }
}
