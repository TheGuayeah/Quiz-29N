using System.Collections.Generic;
using Quiz29N.Data;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quiz29N.UI
{
    /// <summary>
    /// Hexagonal radar (one axis per party) for the Afinidad result, drawn with Painter2D.
    /// Every axis carries the party chip (name in text) and its value, not only its color.
    /// </summary>
    public class HexRadarChart : VisualElement
    {
        public readonly struct Axis
        {
            public readonly PartyDefinition Party;
            /// <summary>0–100.</summary>
            public readonly float Percent;

            public Axis(PartyDefinition party, float percent)
            {
                Party = party;
                Percent = percent;
            }

            public Color Color => Party.brandColor;
        }

        static readonly Color GridColor = new Color(1f, 1f, 1f, 0.25f);
        static readonly Color FillColor = new Color(0.957f, 0.769f, 0.188f, 0.45f);

        readonly List<Axis> axes = new List<Axis>();
        readonly List<VisualElement> labels = new List<VisualElement>();

        public HexRadarChart()
        {
            AddToClassList("radar");
            generateVisualContent += Draw;
            RegisterCallback<GeometryChangedEvent>(_ => PlaceLabels());
        }

        public void SetData(IEnumerable<Axis> data)
        {
            axes.Clear();
            axes.AddRange(data);
            foreach (var label in labels)
                label.RemoveFromHierarchy();
            labels.Clear();
            foreach (var axis in axes)
            {
                var label = new VisualElement();
                label.AddToClassList("radar__label");
                var chip = Ui.MakePartyChip(axis.Party, compact: true);
                // One word per line (FRENTE / AMPLIO): on the side axes a one-line name runs off the chart.
                var name = chip.Q<Label>(className: "party-chip__name");
                name.text = name.text.Replace(' ', '\n');
                label.Add(chip);
                label.Add(Ui.MakeLabel($"{Mathf.RoundToInt(axis.Percent)} %", "radar__percent"));
                // Centered on its anchor whatever the chip width.
                label.style.translate = new Translate(Length.Percent(-50), Length.Percent(-50));
                labels.Add(label);
                Add(label);
            }
            PlaceLabels();
            MarkDirtyRepaint();
        }

        Vector2 Center => new Vector2(contentRect.width * 0.5f, contentRect.height * 0.5f);
        float Radius => Mathf.Min(contentRect.width, contentRect.height) * 0.32f;

        Vector2 Point(int index, float fraction)
        {
            // First axis sits half a step right of the top, then clockwise. With 6 axes that puts
            // axes 0–2 on the right half and 3–5 on the left half (none straight up or down).
            var step = Mathf.PI * 2f / axes.Count;
            var angle = -Mathf.PI / 2f + step * 0.5f + index * step;
            return Center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Radius * fraction;
        }

        void PlaceLabels()
        {
            if (axes.Count == 0 || contentRect.width <= 0)
                return;
            for (var i = 0; i < labels.Count; i++)
            {
                var anchor = Point(i, 1.36f);
                labels[i].style.left = anchor.x;
                labels[i].style.top = anchor.y;
            }
        }

        void Draw(MeshGenerationContext ctx)
        {
            if (axes.Count < 3 || contentRect.width <= 0)
                return;

            var p = ctx.painter2D;
            p.lineWidth = 1.5f;
            p.strokeColor = GridColor;
            foreach (var ring in new[] { 0.25f, 0.5f, 0.75f, 1f })
            {
                p.BeginPath();
                p.MoveTo(Point(0, ring));
                for (var i = 1; i < axes.Count; i++)
                    p.LineTo(Point(i, ring));
                p.ClosePath();
                p.Stroke();
            }
            for (var i = 0; i < axes.Count; i++)
            {
                p.BeginPath();
                p.MoveTo(Center);
                p.LineTo(Point(i, 1f));
                p.Stroke();
            }

            p.BeginPath();
            p.MoveTo(Point(0, Fraction(0)));
            for (var i = 1; i < axes.Count; i++)
                p.LineTo(Point(i, Fraction(i)));
            p.ClosePath();
            p.fillColor = FillColor;
            p.Fill();
            p.strokeColor = Ui.Mustard;
            p.lineWidth = 3f;
            p.Stroke();

            for (var i = 0; i < axes.Count; i++)
            {
                p.BeginPath();
                p.Arc(Point(i, Fraction(i)), 6f, Angle.Degrees(0f), Angle.Degrees(360f));
                p.fillColor = axes[i].Color;
                p.Fill();
                p.strokeColor = Ui.Ink;
                p.lineWidth = 2f;
                p.Stroke();
            }
        }

        float Fraction(int index) => Mathf.Clamp01(axes[index].Percent / 100f);
    }
}
