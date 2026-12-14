using DakhlaQuest.Audio;
using DakhlaQuest.Graphics;
using DakhlaQuest.Models;
using DakhlaQuest.Services;

namespace DakhlaQuest.Views;

public sealed class PlannerView : ScrollablePagePanel
{
    private readonly DakhlaProgressState _state;
    private readonly HassaniAudioEngine _audio;
    private readonly Action _openMap;
    private readonly Action _openPassport;
    private readonly Action<string> _notify;

    private int _daysCount = 2;
    private TravelStyle _style;

    public PlannerView(
        DakhlaProgressState state,
        HassaniAudioEngine audio,
        Action openMap,
        Action openPassport,
        Action<string> notify)
    {
        _state = state;
        _audio = audio;
        _openMap = openMap;
        _openPassport = openPassport;
        _notify = notify;
        _style = state.Profile?.TravelStyle ?? TravelStyle.Equilibre;
        Rebuild();
    }

    public void Rebuild()
    {
        ClearSections();

        // 1. En-tête du planificateur
        var header = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.IndigoDeep, 22, 16);
        header.AddRow(new SahrawiMotifStrip(darkTone: true), 10);

        var topGrid = UiFactory.MakeGrid(58f, 42f);
        var topLeft = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.Indigo, 0, 0) { Margin = new Padding(0) };
        topLeft.AddRow(UiFactory.MakeText(DakhlaI18n.T("plan.eye"), 9f, FontStyle.Bold, SahrawiPalette.GoldSoft), 4);
        topLeft.AddRow(UiFactory.MakeText(DakhlaI18n.T("plan.title"), 16f, FontStyle.Bold, Color.White), 0);

        var topBtns = UiFactory.MakeFlowRow(0);
        topBtns.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        var btnTxt = UiFactory.MakeButton(DakhlaI18n.T("plan.dl"), SahrawiPalette.Gold, SahrawiPalette.Indigo, 0, 36);
        btnTxt.Click += (_, _) => ExportTxt();
        topBtns.Controls.Add(btnTxt);

        var btnMap = UiFactory.MakeButton(DakhlaI18n.T("plan.view_map"), SahrawiPalette.IndigoMid, Color.White, 0, 36);
        btnMap.Margin = new Padding(0, 0, 0, 6);
        btnMap.Click += (_, _) => _openMap();
        topBtns.Controls.Add(btnMap);

        UiFactory.AddGridCell(topGrid, topLeft, 0, 0, 14);
        UiFactory.AddGridCell(topGrid, topBtns, 1, 0, 0);
        header.AddRow(topGrid, 14);

        // Contrôles Durée + Style
        var ctrlGrid = UiFactory.MakeGrid(38f, 62f);

        var durCol = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.Indigo, 0, 0) { Margin = new Padding(0) };
        durCol.AddRow(UiFactory.MakeText(DakhlaI18n.T("plan.dur"), 9f, FontStyle.Bold, SahrawiPalette.GoldSoft), 6);
        var durFlow = UiFactory.MakeFlowRow(0);
        foreach (int d in new[] { 1, 2, 3 })
        {
            bool act = _daysCount == d;
            var db = UiFactory.MakeButton(d == 1 ? DakhlaI18n.T("plan.day_1") : DakhlaI18n.T("plan.days_n", d),
                act ? SahrawiPalette.Amber : SahrawiPalette.IndigoMid, Color.White, 0, 32);
            int dCopy = d;
            db.Click += (_, _) => { _daysCount = dCopy; Rebuild(); };
            durFlow.Controls.Add(db);
        }
        durCol.AddRow(durFlow, 0);

        var styleCol = new BorderedCard(SahrawiPalette.Indigo, SahrawiPalette.Indigo, 0, 0) { Margin = new Padding(0) };
        styleCol.AddRow(UiFactory.MakeText(DakhlaI18n.T("plan.style"), 9f, FontStyle.Bold, SahrawiPalette.GoldSoft), 6);
        var styleFlow = UiFactory.MakeFlowRow(0);
        foreach (var st in Enum.GetValues<TravelStyle>())
        {
            bool act = _style == st;
            var sb = UiFactory.MakeButton(DakhlaI18n.StyleLabel(st),
                act ? SahrawiPalette.Gold : SahrawiPalette.IndigoMid,
                act ? SahrawiPalette.Indigo : Color.White, 0, 32);
            var sCopy = st;
            sb.Click += (_, _) => { _style = sCopy; Rebuild(); };
            styleFlow.Controls.Add(sb);
        }
        styleCol.AddRow(styleFlow, 0);

        UiFactory.AddGridCell(ctrlGrid, durCol, 0, 0, 14);
        UiFactory.AddGridCell(ctrlGrid, styleCol, 1, 0, 0);
        header.AddRow(ctrlGrid, 0);

        AddSection(header, 14);

        // 2. Cartes des jours (1 à 3 jours, 4 créneaux illustrés)
        var plan = DakhlaContentCatalog.GenerateItinerary(_daysCount, _style);
        foreach (var day in plan)
        {
            var dCard = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 18, 16)
            {
                AccentStripe = SahrawiPalette.Amber
            };

            var topBar = UiFactory.MakeGridCard(SahrawiPalette.SandBg, SahrawiPalette.BorderSand, 14);
            var barGrid = UiFactory.MakeGrid(58f, 42f);

            var barLeft = new BorderedCard(SahrawiPalette.SandBg, SahrawiPalette.SandBg, 0, 0) { Margin = new Padding(0) };
            barLeft.AddRow(UiFactory.MakeMonoText(DakhlaI18n.T("plan.day_hdr", day.DayNumber), 9f, FontStyle.Bold, SahrawiPalette.Amber), 2);
            barLeft.AddRow(UiFactory.MakeText(DakhlaI18n.LocalizeDayTitle(day), 12f, FontStyle.Bold, SahrawiPalette.Indigo), 0);

            string meaning = DakhlaI18n.LocalizeDayMeaning(day);
            var phraseBtn = UiFactory.MakeButton($"🔊 {day.HassaniPhrase} · {meaning}", SahrawiPalette.Indigo, Color.White, 0, 34);
            phraseBtn.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            var dayCopy = day;
            phraseBtn.Click += (_, _) => _audio.SpeakHassaniCue(dayCopy.HassaniPhrase, meaning, _state.Language);

            UiFactory.AddGridCell(barGrid, barLeft, 0, 0, 12);
            UiFactory.AddGridCell(barGrid, phraseBtn, 1, 0, 0);
            topBar.AddRow(barGrid, 0);
            dCard.AddRow(topBar, 12);

            var slotsGrid = UiFactory.MakeGrid(25f, 25f, 25f, 25f);
            for (int i = 0; i < day.Slots.Count; i++)
            {
                var sl = day.Slots[i];
                int slotIdx = i;
                var sCard = UiFactory.MakeGridCard(SahrawiPalette.SandBg, SahrawiPalette.BorderSand, 12);
                sCard.AccentStripe = slotIdx switch
                {
                    0 => SahrawiPalette.Gold,
                    1 => SahrawiPalette.Lagoon,
                    2 => SahrawiPalette.Amber,
                    _ => SahrawiPalette.Indigo
                };

                var hdrSlot = UiFactory.MakeGrid(32f, 68f);
                var iconBox = new DoubleBufferedPanel { Size = new Size(34, 34), MinimumSize = new Size(34, 34), BackColor = SahrawiPalette.SandBg };
                iconBox.Paint += (_, e) => SahrawiArtRenderer.DrawPlannerSlotIcon(e.Graphics, new RectangleF(0, 0, iconBox.Width, iconBox.Height), slotIdx);
                var momLbl = UiFactory.MakeText(DakhlaI18n.LocalizeSlotMoment(sl.Moment).ToUpperInvariant(), 8.8f, FontStyle.Bold, SahrawiPalette.Lagoon);
                momLbl.Anchor = AnchorStyles.Left;
                UiFactory.AddGridCell(hdrSlot, iconBox, 0, 0, 6);
                UiFactory.AddGridCell(hdrSlot, momLbl, 1, 0, 0);
                sCard.AddRow(hdrSlot, 6);

                sCard.AddRow(UiFactory.MakeText(sl.Place, 9.8f, FontStyle.Bold, SahrawiPalette.Indigo), 6);
                sCard.AddRow(UiFactory.MakeText(sl.Activity, 8.6f, FontStyle.Regular, SahrawiPalette.SlateText), 8);
                sCard.AddRow(UiFactory.MakeText(DakhlaI18n.T("plan.tip_prefix", sl.Tip), 8.2f, FontStyle.Italic, SahrawiPalette.Amber), 0);
                UiFactory.AddGridCell(slotsGrid, sCard, i, 0, 10);
            }
            dCard.AddRow(slotsGrid, 0);

            AddSection(dCard, 14);
        }

        // 3. Pied de page Passeport & Carte Postale PNG
        var footer = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 20, 14);
        var fGrid = UiFactory.MakeGrid(68f, 32f);
        UiFactory.AddGridCell(fGrid, UiFactory.MakeText(
            DakhlaI18n.T("plan.footer_txt"),
            9.5f, FontStyle.Regular, SahrawiPalette.SlateText), 0, 0, 12);
        var btnPass = UiFactory.MakeButton(DakhlaI18n.T("plan.footer_btn"), SahrawiPalette.Lagoon, Color.White, 0, 36);
        btnPass.Anchor = AnchorStyles.Right;
        btnPass.Click += (_, _) => _openPassport();
        UiFactory.AddGridCell(fGrid, btnPass, 1, 0, 0);
        footer.AddRow(fGrid, 0);
        AddSection(footer, 0);

        FinishLayout(resetScroll: false);
    }

    private void ExportTxt()
    {
        using var sfd = new SaveFileDialog
        {
            Title = "Exporter votre itinéraire Dakhla",
            Filter = "Fichier texte (*.txt)|*.txt",
            FileName = $"itineraire-dakhla-{_daysCount}j.txt"
        };
        if (sfd.ShowDialog() == DialogResult.OK)
        {
            string text = DakhlaStateEngine.FormatItineraryText(_daysCount, _style, _state.Profile);
            File.WriteAllText(sfd.FileName, text, System.Text.Encoding.UTF8);
            _audio.PlayGentleChime();
            _notify(DakhlaI18n.T("plan.exported_toast"));
        }
    }
}
