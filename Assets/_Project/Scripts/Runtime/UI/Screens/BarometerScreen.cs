using System.Collections.Generic;
using System.Linq;
using Quiz29N.Game;
using Quiz29N.Platform;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quiz29N.UI.Screens
{
    /// <summary>
    /// Barómetro: three steps with buttons to go forward and back. Escaños (the player splits the 350 seats with a
    /// slider per party plus "Otros"), Hemiciclo (those seats in the chamber, with the absolute majority) and Pactos
    /// (Sí, Abstención or No per bloc, first or second round). It only does the sums: no poll is
    /// preloaded, no pact is suggested, nothing is shared, saved or sent.
    /// </summary>
    public class BarometerScreen : AppScreen
    {
        public enum Step
        {
            Seats,
            Hemicycle,
            Pacts,
        }

        const string Notice = "Simulación del jugador, no es una encuesta";

        // "Otros" go in gray, with no party colors (design).
        static readonly Color OthersGray = new Color32(0x8A, 0x8F, 0x9C, 0xFF);

        // A simulator, not a quiz: silence like the other modes, so the player can think.
        public override MusicCue Music => MusicCue.Game;

        readonly BarometerSession session;
        readonly Step step;
        readonly ScrollView body;
        readonly Label status;
        readonly Button next;
        Label othersTotal;

        // The player does not score in the Barómetro and there are no challenges: it is a simulator. Each step
        // follows the mockup's order: title, content, totals, notice, buttons.
        public BarometerScreen(AppController app, BarometerSession session, Step step) : base(app)
        {
            this.session = session;
            this.step = step;
            Root = Ui.Load("Barometer");
            body = Q<ScrollView>("body");
            status = Q<Label>("status");
            next = Q<Button>("next");
            var subheading = Q<Label>("subheading");
            var note = Q<Label>("note");

            Q<Button>("back").clicked += app.ShowHome;
            Q<Button>("prev").clicked += OnBack;
            next.clicked += OnNext;

            switch (step)
            {
                case Step.Seats:
                    Q<Label>("heading").text = "TU 29N";
                    subheading.text = "Reparte los 350 escaños";
                    note.text = "Deben sumar 350 para seguir";
                    Q<Button>("prev").text = "INICIO";
                    next.text = "HEMICICLO";
                    BuildSeats();
                    break;
                case Step.Hemicycle:
                    Q<Label>("heading").text = "350 ESCAÑOS";
                    Hide(subheading);
                    Hide(note);
                    Q<Button>("prev").text = "ESCAÑOS";
                    next.text = "PACTOS";
                    status.text = Notice;
                    BuildHemicycle();
                    break;
                default:
                    Q<Label>("heading").text = "¿HAY GOBIERNO?";
                    Hide(subheading);
                    Hide(note);
                    Q<Button>("prev").text = "HEMICICLO";
                    next.text = "INICIO";
                    status.text = Notice;
                    BuildPacts();
                    break;
            }
        }

        static void Hide(VisualElement element) => element.style.display = DisplayStyle.None;

        public override void OnBack()
        {
            if (step == Step.Seats)
                App.ShowHome();
            else
                App.Show(new BarometerScreen(App, session, step - 1));
        }

        void OnNext()
        {
            if (step == Step.Pacts)
                App.ShowHome();
            else if (session.Seats.IsComplete)
                App.Show(new BarometerScreen(App, session, step + 1));
        }

        // Names and chips

        string Name(string id)
        {
            if (id == SeatCounter.OthersId)
                return "Otros";
            return App.Catalog.Find(id)?.displayName ?? id;
        }

        /// <summary>The party chip (brand color and name), or a gray chip for "Otros" and its parties.</summary>
        VisualElement Chip(string id)
        {
            var party = App.Catalog.Find(id);
            if (party != null)
                return Ui.MakePartyChip(party, compact: true);
            var chip = new VisualElement();
            chip.AddToClassList("party-chip");
            chip.AddToClassList("party-chip--compact");
            chip.style.backgroundColor = OthersGray;
            chip.Add(Ui.MakeLabel(Name(id).ToUpperInvariant(), "party-chip__name"));
            return chip;
        }

        Color ColorOf(string id) => App.Catalog.Find(id)?.brandColor ?? OthersGray;

        /// <summary>
        /// Hemicycle order, left half then right half (design: PP, VOX and SALF always on the right). Parties
        /// missing from both lists join the left half before "Otros", so nobody drops out of the chamber.
        /// </summary>
        (List<string> left, List<string> right) Sides()
        {
            var known = session.Seats.PartyIds.Append(SeatCounter.OthersId).ToList();
            var right = App.Config.hemicycleRightOrder.Where(known.Contains).Distinct().ToList();
            var left = App.Config.hemicycleLeftOrder.Where(id => known.Contains(id) && !right.Contains(id)).Distinct().ToList();
            var missing = session.Seats.PartyIds.Where(id => !left.Contains(id) && !right.Contains(id)).ToList();
            var others = left.IndexOf(SeatCounter.OthersId);
            left.InsertRange(others >= 0 ? others : left.Count, missing);
            if (!left.Contains(SeatCounter.OthersId) && !right.Contains(SeatCounter.OthersId))
                left.Add(SeatCounter.OthersId);
            return (left, right);
        }

        // Step 1: seats

        void BuildSeats()
        {
            body.Clear();
            othersTotal = null;
            var seats = session.Seats;
            // Session order, like the party buttons: no party gets a privileged place. "Otros" always last.
            foreach (var id in seats.PartyIds)
                body.Add(SeatRow(id, false));

            if (seats.SplitOthers)
            {
                var group = new VisualElement();
                group.AddToClassList("seat-row");
                var head = new VisualElement();
                head.AddToClassList("seat-row__head");
                head.Add(Chip(SeatCounter.OthersId));
                othersTotal = Ui.MakeLabel("", "seat-row__value");
                head.Add(othersTotal);
                group.Add(head);
                body.Add(group);
                foreach (var id in seats.OtherIds)
                    body.Add(SeatRow(id, true));
            }
            else
            {
                body.Add(SeatRow(SeatCounter.OthersId, false));
            }

            var split = new Toggle("Ajustar «Otros» partido a partido") { value = seats.SplitOthers };
            split.AddToClassList("toggle");
            split.AddToClassList("barometer__toggle");
            split.RegisterValueChangedCallback(e =>
            {
                seats.SetSplitOthers(e.newValue);
                BuildSeats();
            });
            body.Add(split);
            body.Add(Ui.MakeLabel($"«Otros» agrupa a {string.Join(", ", seats.OtherIds)}.", "results__note"));

            UpdateSeatTotals();
        }

        VisualElement SeatRow(string id, bool sub)
        {
            var seats = session.Seats;
            var row = new VisualElement();
            row.AddToClassList("seat-row");
            row.EnableInClassList("seat-row--sub", sub);

            var head = new VisualElement();
            head.AddToClassList("seat-row__head");
            head.Add(Chip(id));
            var value = Ui.MakeLabel(seats.Get(id).ToString(), "seat-row__value");
            head.Add(value);
            row.Add(head);

            var controls = new VisualElement();
            controls.AddToClassList("seat-row__controls");
            var slider = new SliderInt(0, SeatCounter.TotalSeats) { value = seats.Get(id), fill = true };
            slider.AddToClassList("seat-slider");
            slider.RegisterValueChangedCallback(e => Apply(e.newValue));
            // The fill takes the party color (gray for "Otros"); name and number stay next to it.
            slider.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                var fill = slider.Q(className: BaseSlider<int>.fillUssClassName);
                if (fill != null)
                    fill.style.backgroundColor = ColorOf(id);
            });

            // Sliders are coarse on a phone: − and + fine-tune, and repeat while held.
            var minus = StepButton("-", () => Apply(seats.Get(id) - 1));
            var plus = StepButton("+", () => Apply(seats.Get(id) + 1));
            controls.Add(minus);
            controls.Add(slider);
            controls.Add(plus);
            row.Add(controls);
            return row;

            void Apply(int wanted)
            {
                var applied = seats.Set(id, wanted);
                slider.SetValueWithoutNotify(applied);
                value.text = applied.ToString();
                UpdateSeatTotals();
            }
        }

        static Button StepButton(string text, System.Action action)
        {
            var button = new Button { text = text };
            button.clickable = new Clickable(action, 400, 60);
            button.AddToClassList("btn");
            button.AddToClassList("btn--small");
            button.AddToClassList("seat-step");
            return button;
        }

        void UpdateSeatTotals()
        {
            var seats = session.Seats;
            status.text = seats.IsComplete
                ? $"TOTAL: {seats.Total} / {SeatCounter.TotalSeats}"
                : $"TOTAL: {seats.Total} / {SeatCounter.TotalSeats} · FALTAN {seats.Remaining}";
            status.EnableInClassList("barometer__status--done", seats.IsComplete);
            next.SetEnabled(seats.IsComplete);
            // The "Otros" header in split mode shows the sum of its parties.
            if (othersTotal != null)
                othersTotal.text = seats.Get(SeatCounter.OthersId).ToString();
        }

        // Step 2: hemicycle

        void BuildHemicycle()
        {
            body.Clear();
            // Like the mockup: the chamber and its legend sit in the middle of the screen.
            body.AddToClassList("barometer__body--centered");
            var (left, right) = Sides();

            var wrap = new VisualElement();
            wrap.AddToClassList("hemicycle-wrap");
            var view = new HemicycleView();
            view.SetData(SeatCounter.TotalSeats,
                left.Concat(right).Select(id => new HemicycleView.Bloc(ColorOf(id), session.Seats.Get(id))));
            wrap.Add(view);
            wrap.Add(Ui.MakeLabel(SeatCounter.Majority.ToString(), "hemicycle__majority"));
            body.Add(wrap);

            // Legend like the mockup: each side from the center outwards, "Otros" last.
            var legend = new VisualElement();
            legend.AddToClassList("hemicycle__legend");
            legend.Add(LegendColumn(FromCenter(left, true)));
            legend.Add(LegendColumn(FromCenter(right, false)));
            body.Add(legend);
            body.Add(Ui.MakeLabel($"Tu reparto ({session.Seats.Total} / {SeatCounter.TotalSeats})", "barometer__total"));
            next.SetEnabled(session.Seats.IsComplete);
        }

        /// <summary>
        /// One side of the chamber from the center outwards, with "Otros" (a group, not a party) last. The left side
        /// is listed from the far left, so it is reversed; the right side already starts at the center.
        /// </summary>
        static IEnumerable<string> FromCenter(IEnumerable<string> side, bool isLeft)
        {
            var parties = side.Where(id => id != SeatCounter.OthersId).ToList();
            if (isLeft)
                parties.Reverse();
            return parties.Concat(side.Where(id => id == SeatCounter.OthersId));
        }

        VisualElement LegendColumn(IEnumerable<string> ids)
        {
            var column = new VisualElement();
            column.AddToClassList("hemicycle__column");
            foreach (var id in ids)
            {
                var row = new VisualElement();
                row.AddToClassList("legend-row");
                row.Add(Chip(id));
                row.Add(Ui.MakeLabel(session.Seats.Get(id).ToString(), "legend-row__value"));
                column.Add(row);
            }
            return column;
        }

        // Step 3: pacts

        void BuildPacts()
        {
            var scroll = body.scrollOffset;
            body.Clear();
            var pact = session.Pact;
            var round = session.Round;
            var first = round == InvestitureRound.First;

            // Mockup order: the vote bar on top, the vote rows, then the round selector and its rule.
            var order = Sides();
            var blocs = order.left.Concat(order.right).ToList();
            body.Add(VoteBar(PactVote.Yes, $"SÍES: {pact.Yes} de {SeatCounter.TotalSeats}", blocs, first));
            if (!first)
                body.Add(VoteBar(PactVote.No, $"NOES: {pact.No} de {SeatCounter.TotalSeats}", blocs, false));

            var header = new VisualElement();
            header.AddToClassList("vote-row");
            header.AddToClassList("vote-row--header");
            header.Add(Ui.MakeLabel("", "vote-row__name"));
            foreach (var text in new[] { "SÍ", "ABS", "NO" })
                header.Add(Ui.MakeLabel(text, "vote-row__column"));
            body.Add(header);
            // Session order, like the seat sliders; blocs without seats have no vote.
            var seats = session.Seats;
            foreach (var id in seats.Blocs.Where(id => seats.Get(id) > 0))
                body.Add(VoteRow(id));

            var rounds = new VisualElement();
            rounds.AddToClassList("round-selector");
            rounds.Add(RoundButton("1ª VUELTA", InvestitureRound.First));
            rounds.Add(RoundButton("2ª VUELTA", InvestitureRound.Second));
            body.Add(rounds);
            body.Add(Ui.MakeLabel(first
                ? $"Hacen falta {SeatCounter.Majority} síes"
                : "Hacen falta más síes que noes", "barometer__rule"));

            body.schedule.Execute(() => body.scrollOffset = scroll);
        }

        Button RoundButton(string text, InvestitureRound round)
        {
            var button = Ui.MakeButton(text, () =>
            {
                session.Round = round;
                OnPactChanged();
            }, "btn", "btn--small", "round-selector__button");
            button.EnableInClassList("btn--selected", session.Round == round);
            return button;
        }

        /// <summary>
        /// Seats voting <paramref name="vote"/>, colored by bloc in hemicycle order, over the 350 seats. The first round
        /// marks the 176 needed.
        /// </summary>
        VisualElement VoteBar(PactVote vote, string label, IEnumerable<string> blocs, bool majorityMark)
        {
            var box = new VisualElement();
            box.AddToClassList("pact-bar");
            var track = new VisualElement();
            track.AddToClassList("pact-bar__track");
            foreach (var id in blocs)
            {
                // In split mode "otros" holds no vote itself: its parties vote one by one.
                if (id == SeatCounter.OthersId && session.Seats.SplitOthers)
                {
                    foreach (var other in session.Seats.OtherIds.Where(o => session.Pact.Get(o) == vote))
                        track.Add(Segment(session.Seats.Get(other), OthersGray));
                    continue;
                }
                var seats = session.Seats.Get(id);
                if (seats > 0 && session.Pact.Get(id) == vote)
                    track.Add(Segment(seats, ColorOf(id)));
            }
            if (majorityMark)
            {
                var mark = new VisualElement();
                mark.AddToClassList("pact-bar__mark");
                mark.style.left = Length.Percent(100f * SeatCounter.Majority / SeatCounter.TotalSeats);
                track.Add(mark);
            }
            box.Add(track);
            box.Add(Ui.MakeLabel(label, "pact-bar__label"));
            if (majorityMark)
            {
                // The number under the mark, like the mockup.
                var number = Ui.MakeLabel(SeatCounter.Majority.ToString(), "pact-bar__mark-label");
                number.style.left = Length.Percent(100f * SeatCounter.Majority / SeatCounter.TotalSeats);
                box.Add(number);
            }
            return box;
        }

        static VisualElement Segment(int seats, Color color)
        {
            var segment = new VisualElement();
            segment.AddToClassList("pact-bar__segment");
            segment.style.width = Length.Percent(100f * seats / SeatCounter.TotalSeats);
            segment.style.backgroundColor = color;
            return segment;
        }

        VisualElement VoteRow(string id)
        {
            var row = new VisualElement();
            row.AddToClassList("vote-row");
            var name = new VisualElement();
            name.AddToClassList("vote-row__name");
            name.Add(Chip(id));
            name.Add(Ui.MakeLabel(session.Seats.Get(id).ToString(), "vote-row__seats"));
            row.Add(name);
            foreach (var (vote, text) in new[] { (PactVote.Yes, "SÍ"), (PactVote.Abstain, "ABS"), (PactVote.No, "NO") })
            {
                var button = Ui.MakeButton(text, () =>
                {
                    session.Pact.Set(id, vote);
                    OnPactChanged();
                }, "vote-button");
                button.EnableInClassList("vote-button--selected", session.Pact.Get(id) == vote);
                row.Add(button);
            }
            return row;
        }

        void OnPactChanged() => BuildPacts();
    }
}
