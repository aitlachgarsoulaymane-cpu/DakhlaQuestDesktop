using DakhlaQuest.Audio;
using DakhlaQuest.Graphics;
using DakhlaQuest.Models;
using DakhlaQuest.Services;

namespace DakhlaQuest.Views;

public sealed class StagesView : ScrollablePagePanel
{
    private readonly DakhlaProgressState _state;
    private readonly HassaniAudioEngine _audio;
    private readonly Action _onProgressChanged;
    private readonly Action<string> _notify;

    private string? _selectedOptionId;
    private readonly Dictionary<string, int> _matchAnswers = new();
    private readonly List<string> _sequenceOrder = new();
    private readonly System.Windows.Forms.Timer _sceneTimer;
    private float _animPhase;
    private DoubleBufferedPanel? _stageBanner;
    private DoubleBufferedPanel? _badgePreview;

    public StagesView(
        DakhlaProgressState state,
        HassaniAudioEngine audio,
        Action onProgressChanged,
        Action<string> notify)
    {
        _state = state;
        _audio = audio;
        _onProgressChanged = onProgressChanged;
        _notify = notify;

        _sceneTimer = new System.Windows.Forms.Timer { Interval = 45 };
        _sceneTimer.Tick += (_, _) =>
        {
            _animPhase += 0.045f;
            if (_stageBanner is { IsDisposed: false }) _stageBanner.Invalidate();
            if (_badgePreview is { IsDisposed: false }) _badgePreview.Invalidate();
        };
        VisibleChanged += (_, _) => _sceneTimer.Enabled = Visible;

        Rebuild();
        _sceneTimer.Start();
    }

    public void SelectStage(string stageId)
    {
        _state.ActiveStageId = stageId;
        _selectedOptionId = null;
        _matchAnswers.Clear();
        _sequenceOrder.Clear();
        Rebuild();
    }

    public void Rebuild()
    {
        ClearSections();

        var stages = DakhlaStateEngine.GetRecommendedStages(_state.Profile);
        var activeStage = stages.FirstOrDefault(s => s.Id == _state.ActiveStageId) ?? stages[0];
        _state.ActiveStageId = activeStage.Id;

        var tabBar = UiFactory.MakeFlowRow(10);
        foreach (var st in stages)
        {
            bool sel = st.Id == activeStage.Id;
            bool done = _state.StageResults.TryGetValue(st.Id, out var r) && r.Completed;
            var btn = UiFactory.MakeButton(
                $"0{st.Order}. {DakhlaI18n.ThemeLabel(st.Theme)}" + (done ? " ✓" : ""),
                sel ? SahrawiPalette.Indigo : done ? SahrawiPalette.Emerald : Color.White,
                sel || done ? Color.White : SahrawiPalette.Indigo, 0, 36);
            string idCopy = st.Id;
            btn.Click += (_, _) => SelectStage(idCopy);
            tabBar.Controls.Add(btn);
        }
        AddSection(tabBar, 10);

        var card = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 24, 18)
        {
            AccentStripe = SahrawiPalette.Lagoon
        };
        card.AddRow(new SahrawiMotifStrip(darkTone: false), 10);

        int docIdx = activeStage.Theme switch
        {
            InterestTheme.Lagune => 2,
            InterestTheme.Biodiversite => 3,
            InterestTheme.Patrimoine => 0,
            _ => 1
        };
        string stagePhoto = activeStage.Theme switch
        {
            InterestTheme.Lagune => "lagune",
            InterestTheme.Biodiversite => "biodiversite",
            InterestTheme.Patrimoine => "patrimoine",
            _ => "littoral"
        };
        bool stageDone = _state.StageResults.TryGetValue(activeStage.Id, out var stRes) && stRes.Completed;
        var stageBadge = DakhlaContentCatalog.Badges.FirstOrDefault(b => b.Code == activeStage.BadgeCode)
                         ?? DakhlaContentCatalog.Badges[0];
        string locBadgeTitle = DakhlaI18n.BadgeTitle(stageBadge);

        var topGrid = UiFactory.MakeGrid(76f, 24f);

        _stageBanner = new DoubleBufferedPanel
        {
            Height = 160,
            MinimumSize = new Size(0, 160),
            BackColor = SahrawiPalette.IndigoDeep
        };
        _stageBanner.Paint += (_, e) =>
        {
            var r = new RectangleF(0, 0, _stageBanner.Width, _stageBanner.Height);
            float p = 0.5f + 0.5f * MathF.Sin(_animPhase * 0.45f);
            if (!SahrawiArtRenderer.DrawPhotoCover(e.Graphics, r, stagePhoto, 1.03f + p * 0.04f, (p - 0.5f) * 0.02f))
            {
                var doc = DakhlaContentCatalog.DocumentaryVideos[docIdx];
                SahrawiArtRenderer.RenderDocumentaryFrame(
                    e.Graphics, r, doc, doc.Scenes[0], p, _animPhase, Array.Empty<DocParticle>(), showOverlayText: false);
            }
            using var scrim = new System.Drawing.Drawing2D.LinearGradientBrush(
                new PointF(0, _stageBanner.Height - 78),
                new PointF(0, _stageBanner.Height),
                Color.FromArgb(0, 11, 28, 54),
                Color.FromArgb(230, 11, 28, 54));
            e.Graphics.FillRectangle(scrim, 0, _stageBanner.Height - 78, _stageBanner.Width, 78);
            using var goldBr = new SolidBrush(SahrawiPalette.GoldSoft);
            e.Graphics.DrawString(DakhlaI18n.StageTitle(activeStage), UiFactory.GetFont("Segoe UI", 12.5f, FontStyle.Bold), Brushes.White, 14, _stageBanner.Height - 50);
            e.Graphics.DrawString($"{DakhlaI18n.StageZoneLabel(activeStage)} · {activeStage.MapPoint.Gps}", UiFactory.GetFont("Segoe UI", 9f, FontStyle.Bold), goldBr, 14, _stageBanner.Height - 25);
        };

        var badgeCard = UiFactory.MakeGridCard(SahrawiPalette.SandBg, stageDone ? SahrawiPalette.Emerald : SahrawiPalette.BorderSand, 10);
        _badgePreview = new DoubleBufferedPanel { Height = 82, MinimumSize = new Size(82, 82), BackColor = SahrawiPalette.SandBg };
        _badgePreview.Paint += (_, e) => SahrawiArtRenderer.DrawBadgeMedallion(
            e.Graphics, new RectangleF(0, 0, _badgePreview.Width, _badgePreview.Height), stageBadge, stageDone, _animPhase);
        badgeCard.AddRow(_badgePreview, 4);
        var bLbl = UiFactory.MakeText(DakhlaI18n.T(stageDone ? "st.badge_done" : "st.badge_todo", locBadgeTitle),
            8.6f, FontStyle.Bold, stageDone ? SahrawiPalette.Emerald : SahrawiPalette.Indigo);
        bLbl.TextAlign = ContentAlignment.MiddleCenter;
        badgeCard.AddRow(bLbl, 0);

        UiFactory.AddGridCell(topGrid, _stageBanner, 0, 0, 14);
        UiFactory.AddGridCell(topGrid, badgeCard, 1, 0, 0);
        card.AddRow(topGrid, 14);

        var stHdrSplit = UiFactory.MakeGrid(74f, 26f);
        var stHdrLeft = new BorderedCard(Color.White, Color.White, 0, 0) { Margin = new Padding(0) };
        stHdrLeft.AddRow(UiFactory.MakeText(
            DakhlaI18n.T("st.space_hdr", activeStage.Order, DakhlaI18n.ThemeLabel(activeStage.Theme)),
            9.2f, FontStyle.Bold, SahrawiPalette.Amber), 2);
        stHdrLeft.AddRow(UiFactory.MakeText(DakhlaI18n.StageSubtitle(activeStage), 11f, FontStyle.Bold, SahrawiPalette.Lagoon), 0);

        var linkedWord = DakhlaContentCatalog.HassaniWords.FirstOrDefault(w => w.LinkedStageId == activeStage.Id)
                         ?? DakhlaContentCatalog.HassaniWords[0];
        var speakStageBtn = UiFactory.MakeButton(
            $"{DakhlaI18n.T("st.speak_btn")} ({linkedWord.Word})",
            SahrawiPalette.Indigo, Color.White, 0, 34);
        speakStageBtn.Anchor = AnchorStyles.Right | AnchorStyles.Top;
        speakStageBtn.Click += (_, _) => _audio.SpeakHassaniWord(linkedWord, _state.Language);

        UiFactory.AddGridCell(stHdrSplit, stHdrLeft, 0, 0, 12);
        UiFactory.AddGridCell(stHdrSplit, speakStageBtn, 1, 0, 0);
        card.AddRow(stHdrSplit, 14);

        var split = UiFactory.MakeGrid(50f, 50f);

        var docCol = new BorderedCard(Color.White, Color.White, 0, 0) { Margin = new Padding(0) };
        docCol.AddRow(UiFactory.MakeText(DakhlaI18n.StageEditorial(activeStage), 9.6f, FontStyle.Regular, SahrawiPalette.SlateText), 14);

        var facts = DakhlaI18n.StageKeyFacts(activeStage);
        var factsGrid = UiFactory.MakeGrid(33.33f, 33.33f, 33.33f);
        for (int i = 0; i < facts.Count; i++)
        {
            var fact = facts[i];
            var fc = UiFactory.MakeGridCard(SahrawiPalette.SandBg, SahrawiPalette.BorderSand, 10);
            fc.AddRow(UiFactory.MakeText(fact.Label, 8.2f, FontStyle.Regular, SahrawiPalette.SlateText), 2);
            fc.AddRow(UiFactory.MakeMonoText(fact.Value, 10.2f, FontStyle.Bold, SahrawiPalette.Indigo), 0);
            UiFactory.AddGridCell(factsGrid, fc, i, 0, 10);
        }
        docCol.AddRow(factsGrid, 14);

        docCol.AddRow(UiFactory.MakeText(DakhlaI18n.T("st.takeaway", DakhlaI18n.StageTakeaway(activeStage)),
            9.2f, FontStyle.Italic, SahrawiPalette.Indigo), 10);
        docCol.AddRow(UiFactory.MakeText(DakhlaI18n.T("st.sources", string.Join(" · ", DakhlaI18n.StageSources(activeStage))),
            8.4f, FontStyle.Regular, SahrawiPalette.SlateText), 0);

        var actPanel = UiFactory.MakeGridCard(SahrawiPalette.SandBg, SahrawiPalette.BorderSand, 18);
        actPanel.AddRow(UiFactory.MakeMonoText(DakhlaI18n.T("st.challenge_hdr", activeStage.XpReward),
            9.5f, FontStyle.Bold, SahrawiPalette.Amber), 6);
        actPanel.AddRow(UiFactory.MakeText(DakhlaI18n.StageActivityPrompt(activeStage),
            9.8f, FontStyle.Bold, SahrawiPalette.Indigo), 8);
        actPanel.AddRow(UiFactory.MakeText(DakhlaI18n.T("st.hint", DakhlaI18n.StageActivityHint(activeStage)),
            8.8f, FontStyle.Italic, SahrawiPalette.Lagoon), 14);

        if (activeStage.Activity.Kind is ActivityKind.ScenarioQuiz or ActivityKind.EcoDecision)
        {
            BuildQuizActivity(actPanel, activeStage);
        }
        else if (activeStage.Activity.Kind == ActivityKind.EcologicalMatching)
        {
            BuildMatchingActivity(actPanel, activeStage);
        }
        else
        {
            BuildOrderSequenceActivity(actPanel, activeStage);
        }

        UiFactory.AddGridCell(split, docCol, 0, 0, 22);
        UiFactory.AddGridCell(split, actPanel, 1, 0, 0);
        card.AddRow(split, 0);

        AddSection(card, 0);
        FinishLayout(resetScroll: true);
    }

    private void BuildQuizActivity(BorderedCard actPanel, PedagogicalStage stage)
    {
        foreach (var opt in stage.Activity.Options)
        {
            bool sel = _selectedOptionId == opt.Id;
            var btn = new Button
            {
                Text = DakhlaI18n.StageOptionLabel(opt),
                UseMnemonic = false,
                RightToLeft = DakhlaI18n.IsAr ? RightToLeft.Yes : RightToLeft.No,
                BackColor = sel ? SahrawiPalette.Indigo : Color.White,
                ForeColor = sel ? Color.White : SahrawiPalette.Indigo,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.2f, FontStyle.Bold),
                Cursor = Cursors.Hand,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                MinimumSize = new Size(0, 48),
                Dock = DockStyle.Top,
                TextAlign = DakhlaI18n.IsAr ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 8, 12, 8)
            };
            btn.FlatAppearance.BorderColor = sel ? SahrawiPalette.Indigo : SahrawiPalette.BorderSand;
            string optId = opt.Id;
            btn.Click += (_, _) =>
            {
                _selectedOptionId = optId;
                _audio.PlayGentleChime();
                Rebuild();
            };
            actPanel.AddRow(btn, 8);
        }

        var valBtn = UiFactory.MakeButton(DakhlaI18n.T("st.validate"), SahrawiPalette.Amber, Color.White, 0, 38);
        valBtn.Enabled = _selectedOptionId != null;
        valBtn.Click += (_, _) =>
        {
            var chosen = stage.Activity.Options.First(o => o.Id == _selectedOptionId);
            RecordStageResult(stage, chosen.IsCorrect, DakhlaI18n.StageOptionExplanation(chosen));
        };
        actPanel.AddRow(valBtn, 12);

        AddResultFeedback(actPanel, stage);
    }

    private void BuildMatchingActivity(BorderedCard actPanel, PedagogicalStage stage)
    {
        var pairs = stage.Activity.MatchingPairs;
        var localizedPairs = pairs.Select(p => DakhlaI18n.StageMatchingPair(p)).ToList();

        for (int i = 0; i < pairs.Count; i++)
        {
            var pair = pairs[i];
            var loc = localizedPairs[i];
            actPanel.AddRow(UiFactory.MakeText(loc.LeftItem, 9.2f, FontStyle.Bold, SahrawiPalette.Indigo), 4);
            var cb = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                RightToLeft = DakhlaI18n.IsAr ? RightToLeft.Yes : RightToLeft.No,
                Font = new Font("Segoe UI", 9f),
                Dock = DockStyle.Top
            };
            cb.Items.Add(DakhlaI18n.T("st.select_role"));
            foreach (var lp in localizedPairs) cb.Items.Add(lp.RightItem);

            cb.SelectedIndex = _matchAnswers.TryGetValue(pair.Id, out int selIdx) ? selIdx + 1 : 0;
            string pid = pair.Id;
            cb.SelectedIndexChanged += (_, _) =>
            {
                if (cb.SelectedIndex > 0) _matchAnswers[pid] = cb.SelectedIndex - 1;
                else _matchAnswers.Remove(pid);
            };
            actPanel.AddRow(cb, 10);
        }

        var valBtn = UiFactory.MakeButton(DakhlaI18n.T("st.verify_match"), SahrawiPalette.Amber, Color.White, 0, 38);
        valBtn.Click += (_, _) =>
        {
            bool allAnswered = pairs.All(p => _matchAnswers.ContainsKey(p.Id));
            if (!allAnswered)
            {
                _notify(DakhlaI18n.T("st.select_role"));
                return;
            }
            bool allCorrect = true;
            for (int i = 0; i < pairs.Count; i++)
            {
                if (_matchAnswers[pairs[i].Id] != i) allCorrect = false;
            }
            string note = allCorrect
                ? DakhlaI18n.StageTakeaway(stage)
                : DakhlaI18n.T("st.match_error");
            RecordStageResult(stage, allCorrect, note);
        };
        actPanel.AddRow(valBtn, 12);

        AddResultFeedback(actPanel, stage);
    }

    private void BuildOrderSequenceActivity(BorderedCard actPanel, PedagogicalStage stage)
    {
        if (_sequenceOrder.Count == 0)
        {
            var steps = stage.Activity.SequenceSteps;
            if (steps.Count == 3)
                _sequenceOrder.AddRange(new[] { steps[2].Id, steps[0].Id, steps[1].Id });
            else
                _sequenceOrder.AddRange(steps.Select(s => s.Id));
        }

        for (int i = 0; i < _sequenceOrder.Count; i++)
        {
            string stepId = _sequenceOrder[i];
            var step = stage.Activity.SequenceSteps.First(s => s.Id == stepId);

            var rowCard = new BorderedCard(Color.White, SahrawiPalette.BorderSand, 12, 10) { Margin = new Padding(0) };
            var rowGrid = UiFactory.MakeGrid(76f, 24f);
            UiFactory.AddGridCell(rowGrid, UiFactory.MakeText(DakhlaI18n.StageSequenceStepText(step), 9f, FontStyle.Bold, SahrawiPalette.Indigo), 0, 0, 8);

            var arrows = UiFactory.MakeFlowRow(0);
            arrows.Anchor = AnchorStyles.Right;
            int idx = i;
            var up = UiFactory.MakeButton("↑", SahrawiPalette.SandSoft, SahrawiPalette.Indigo, 36, 30);
            up.Padding = new Padding(8, 2, 8, 2);
            up.Enabled = idx > 0;
            up.Click += (_, _) =>
            {
                (_sequenceOrder[idx - 1], _sequenceOrder[idx]) = (_sequenceOrder[idx], _sequenceOrder[idx - 1]);
                _audio.PlayGentleChime();
                Rebuild();
            };
            arrows.Controls.Add(up);

            var down = UiFactory.MakeButton("↓", SahrawiPalette.SandSoft, SahrawiPalette.Indigo, 36, 30);
            down.Padding = new Padding(8, 2, 8, 2);
            down.Enabled = idx < _sequenceOrder.Count - 1;
            down.Click += (_, _) =>
            {
                (_sequenceOrder[idx + 1], _sequenceOrder[idx]) = (_sequenceOrder[idx], _sequenceOrder[idx + 1]);
                _audio.PlayGentleChime();
                Rebuild();
            };
            arrows.Controls.Add(down);

            UiFactory.AddGridCell(rowGrid, arrows, 1, 0, 0);
            rowCard.AddRow(rowGrid, 0);
            actPanel.AddRow(rowCard, 8);
        }

        var valBtn = UiFactory.MakeButton(DakhlaI18n.T("st.validate_order"), SahrawiPalette.Amber, Color.White, 0, 38);
        valBtn.Click += (_, _) =>
        {
            bool ok = true;
            for (int i = 0; i < _sequenceOrder.Count; i++)
            {
                var st = stage.Activity.SequenceSteps.First(s => s.Id == _sequenceOrder[i]);
                if (st.CorrectPosition != i + 1) ok = false;
            }
            RecordStageResult(stage, ok, DakhlaI18n.StageSequenceExplanation(stage));
        };
        actPanel.AddRow(valBtn, 12);

        AddResultFeedback(actPanel, stage);
    }

    private void RecordStageResult(PedagogicalStage stage, bool isCorrect, string note)
    {
        _state.StageResults.TryGetValue(stage.Id, out var prev);
        int earned = isCorrect ? stage.XpReward : Math.Max(40, stage.XpReward / 2);
        if (prev != null && prev.ScoreEarned > earned) earned = prev.ScoreEarned;

        _state.StageResults[stage.Id] = new StageResult
        {
            StageId = stage.Id,
            Completed = true,
            IsCorrect = isCorrect || (prev?.IsCorrect ?? false),
            Attempts = (prev?.Attempts ?? 0) + 1,
            ScoreEarned = earned,
            AnsweredAt = DateTime.UtcNow.ToString("O"),
            SummaryNote = note
        };

        if (isCorrect) _audio.PlayVictoryFanfare();
        else _audio.PlayGentleChime();

        _notify(DakhlaI18n.T("st.stage_validated_toast", DakhlaI18n.StageTitle(stage)));
        _onProgressChanged();
        Rebuild();
    }

    private void AddResultFeedback(BorderedCard actPanel, PedagogicalStage stage)
    {
        if (_state.StageResults.TryGetValue(stage.Id, out var res) && res.Completed)
        {
            var badge = DakhlaContentCatalog.Badges.FirstOrDefault(b => b.Code == stage.BadgeCode);
            string badgeName = badge != null ? DakhlaI18n.BadgeTitle(badge) : stage.BadgeTitle;
            var box = new BorderedCard(
                res.IsCorrect ? Color.FromArgb(236, 253, 245) : Color.FromArgb(255, 251, 235),
                res.IsCorrect ? SahrawiPalette.Emerald : SahrawiPalette.Amber, 14, 12);
            box.AddRow(UiFactory.MakeText(
                DakhlaI18n.T(res.IsCorrect ? "st.res_ok" : "st.res_done", res.ScoreEarned, badgeName),
                9.2f, FontStyle.Bold, res.IsCorrect ? SahrawiPalette.Emerald : SahrawiPalette.Amber), 4);
            box.AddRow(UiFactory.MakeText(res.SummaryNote, 8.8f, FontStyle.Regular, SahrawiPalette.Indigo), 0);
            actPanel.AddRow(box, 0);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _sceneTimer.Stop();
            _sceneTimer.Dispose();
        }
        base.Dispose(disposing);
    }
}
