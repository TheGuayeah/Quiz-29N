using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quiz29N.UI
{
    /// <summary>
    /// Hexagonal radar (one axis per party) for the Afinidad result, drawn with Painter2D.
    /// Every axis carries the party name and its value in text, not only its color.
    /// </summary>
    public class HexRadarChart : VisualElement
    {
        public readonly struct Axis
        {
            public readonly string Label;
            /// <summary>0–100.</summary>
            public readonly float Percent;
            public readonly Color Color;

            public Axis(string label, float percent, Color color)
            {
                Label = label;
                Percent = percent;
                Color = color;
            }
        }

        static readonly Color GridColor = new Color(1f, 1f, 1f, 0.25f);
        static readonly Color FillColor = new Color(0.957f, 0.769f, 0.188f, 0.45f);

        readonly List<Axis> axes = new List<Axis>();
        readonly List<Label> labels = new List<Label>();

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
                var label = Ui.MakeLabel($"{axis.Label}\n{Mathf.RoundToInt(axis.Percent)} %", "radar__label");
                label.style.position = Position.Absolute;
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
            // First axis points up, then clockwise.
            var angle = -Mathf.PI / 2f + index * Mathf.PI * 2f / axes.Count;
            return Center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Radius * fraction;
        }

        void PlaceLabels()
        {
            if (axes.Count == 0 || contentRect.width <= 0)
                return;
            for (var i = 0; i < labels.Count; i++)
            {
                var anchor = Point(i, 1.32f);
                var label = labels[i];
                // Width is fixed in USS (.radar__label) so the label can be centered on its anchor.
                label.style.left = anchor.x - 48f;
                label.style.top = anchor.y - 18f;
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
