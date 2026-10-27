using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quiz29N.UI
{
    /// <summary>
    /// Barómetro hemicycle: one dot per seat in concentric rows, drawn with Painter2D. Blocs fill it from left to
    /// right in the order given, and a dashed line marks the absolute majority at the top. Names and seat counts
    /// go in the legend next to it, so color is never the only cue.
    /// </summary>
    public class HemicycleView : VisualElement
    {
        public readonly struct Seat
        {
            /// <summary>Degrees: 180 is the far left, 0 the far right.</summary>
            public readonly float Angle;
            /// <summary>Distance from the center, as a fraction of the outer radius.</summary>
            public readonly float Radius;

            public Seat(float angle, float radius)
            {
                Angle = angle;
                Radius = radius;
            }
        }

        public readonly struct Bloc
        {
            public readonly Color Color;
            public readonly int Seats;

            public Bloc(Color color, int seats)
            {
                Color = color;
                Seats = seats;
            }
        }

        // Ten rows keep the gap between seats in a row close to the gap between rows, so dots never touch.
        const int Rows = 10;
        const float InnerRadius = 0.36f;
        // Dot radius as a fraction of the tightest seat spacing: the rest is air between seats.
        const float DotSize = 0.36f;
        static readonly Color EmptySeat = new Color(1f, 1f, 1f, 0.12f);
        // Soft drop shadow under every seat, offset down and to the right by a fraction of the dot radius.
        static readonly Color SeatShadow = new Color(0.078f, 0.09f, 0.12f, 0.55f);
        const float ShadowOffset = 0.45f;

        readonly List<Bloc> blocs = new List<Bloc>();
        List<Seat> seatLayout = new List<Seat>();
        // Tightest distance between neighbors, along a row or across rows, as a fraction of the outer radius.
        float seatSpacing;
        int totalSeats;

        public HemicycleView()
        {
            AddToClassList("hemicycle");
            generateVisualContent += Draw;
        }

        /// <param name="data">Blocs from left to right. Seats left over stay empty.</param>
        public void SetData(int total, IEnumerable<Bloc> data)
        {
            if (total != totalSeats)
            {
                totalSeats = total;
                seatLayout = Layout(total);
                seatSpacing = Spacing(seatLayout);
            }
            blocs.Clear();
            blocs.AddRange(data);
            MarkDirtyRepaint();
        }

        /// <summary>
        /// Seat positions sorted from left to right, so each bloc takes a wedge. Each row gets seats in proportion to
        /// its length, like the real chamber.
        /// </summary>
        public static List<Seat> Layout(int total)
        {
            var radii = Enumerable.Range(0, Rows).Select(i => InnerRadius + (1f - InnerRadius) * i / (Rows - 1)).ToList();
            var sum = radii.Sum();
            var counts = radii.Select(r => Mathf.FloorToInt(total * r / sum)).ToList();
            // Rounding leftovers go to the outer rows, which have the most room.
            for (var i = Rows - 1; counts.Sum() < total; i = (i + Rows - 1) % Rows)
                counts[i]++;

            var seats = new List<Seat>(total);
            for (var row = 0; row < Rows; row++)
            {
                var n = counts[row];
                for (var k = 0; k < n; k++)
                    seats.Add(new Seat(n == 1 ? 90f : 180f - 180f * k / (n - 1), radii[row]));
            }
            // Same angle: the inner seat first, so wedges grow outwards evenly.
            return seats.OrderByDescending(s => s.Angle).ThenBy(s => s.Radius).ToList();
        }

        static float Spacing(List<Seat> seats)
        {
            var spacing = (1f - InnerRadius) / (Rows - 1);
            foreach (var row in seats.GroupBy(s => s.Radius))
            {
                var n = row.Count();
                if (n > 1)
                    spacing = Mathf.Min(spacing, Mathf.PI * row.Key / (n - 1));
            }
            return spacing;
        }

        void Draw(MeshGenerationContext ctx)
        {
            var rect = contentRect;
            if (rect.width <= 0 || rect.height <= 0 || seatLayout.Count == 0)
                return;

            var outer = Mathf.Min(rect.width * 0.5f, rect.height) * 0.94f;
            var center = new Vector2(rect.width * 0.5f, rect.height - 2f);
            var dot = seatSpacing * outer * DotSize;

            var p = ctx.painter2D;
            // Shadows first, all of them, so no shadow falls on a neighboring seat.
            var shadow = new Vector2(dot * ShadowOffset * 0.6f, dot * ShadowOffset);
            foreach (var seat in seatLayout)
                DrawSeat(p, Position(seat, center, outer) + shadow, dot, SeatShadow);

            var index = 0;
            foreach (var bloc in blocs)
            {
                for (var s = 0; s < bloc.Seats && index < seatLayout.Count; s++, index++)
                    DrawSeat(p, Position(seatLayout[index], center, outer), dot, bloc.Color);
            }
            for (; index < seatLayout.Count; index++)
                DrawSeat(p, Position(seatLayout[index], center, outer), dot, EmptySeat);

            // Absolute majority: a thick dashed line straight up the middle, from below the inner row up to the
            // "176" label above the chamber. A dark outline under the mustard keeps it visible over any color.
            var from = center.y - outer * InnerRadius + dot * 3f;
            const float to = 0f;
            p.lineCap = LineCap.Butt;
            MajorityDashes(p, center.x, from, to, Ui.Ink, 6.5f, 1.5f);
            MajorityDashes(p, center.x, from, to, Ui.Mustard, 3.5f, 0f);
        }

        static void MajorityDashes(Painter2D p, float x, float from, float to, Color color, float width, float extend)
        {
            p.strokeColor = color;
            p.lineWidth = width;
            for (var y = from; y > to; y -= 11f)
            {
                p.BeginPath();
                p.MoveTo(new Vector2(x, y + extend));
                p.LineTo(new Vector2(x, Mathf.Max(to, y - 7f - extend)));
                p.Stroke();
            }
        }

        static Vector2 Position(Seat seat, Vector2 center, float outer)
        {
            var radians = seat.Angle * Mathf.Deg2Rad;
            return center + new Vector2(Mathf.Cos(radians), -Mathf.Sin(radians)) * seat.Radius * outer;
        }

        static void DrawSeat(Painter2D p, Vector2 position, float radius, Color color)
        {
            p.BeginPath();
            p.Arc(position, radius, Angle.Degrees(0f), Angle.Degrees(360f));
            p.fillColor = color;
            p.Fill();
        }
    }
}
