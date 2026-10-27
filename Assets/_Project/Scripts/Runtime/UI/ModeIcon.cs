using Quiz29N.Game;
using UnityEngine;
using UnityEngine.UIElements;

namespace Quiz29N.UI
{
    /// <summary>Line icon for each game mode on the home screen.</summary>
    public class ModeIcon : LineIcon
    {
        readonly GameMode mode;

        public ModeIcon(GameMode mode) : base("mode-icon")
        {
            this.mode = mode;
        }

        protected override bool BuildPath(Painter2D p)
        {
            switch (mode)
            {
                case GameMode.Classic:
                    // Question mark: whose proposal is it? The dot is filled in DrawFills.
                    p.Arc(V(12, 8.5f), S(4.5f), Angle.Degrees(180f), Angle.Degrees(400f));
                    p.LineTo(V(12, 13.5f));
                    p.LineTo(V(12, 15.5f));
                    return true;

                case GameMode.ByTopic:
                    // Tag with its hole.
                    p.MoveTo(V(3, 3)); p.LineTo(V(12, 3)); p.LineTo(V(21, 12)); p.LineTo(V(12, 21)); p.LineTo(V(3, 12)); p.ClosePath();
                    p.MoveTo(V(9, 7.5f));
                    p.Arc(V(7.5f, 7.5f), S(1.5f), Angle.Degrees(0f), Angle.Degrees(360f));
                    return true;

                case GameMode.Affinity:
                    // Crossed-out eye: the mode is called "A ciegas", proposals are picked blind.
                    p.MoveTo(V(2, 12));
                    p.BezierCurveTo(V(6, 5.5f), V(18, 5.5f), V(22, 12));
                    p.BezierCurveTo(V(18, 18.5f), V(6, 18.5f), V(2, 12));
                    p.MoveTo(V(15, 12));
                    p.Arc(V(12, 12), S(3f), Angle.Degrees(0f), Angle.Degrees(360f));
                    p.MoveTo(V(3.5f, 3.5f)); p.LineTo(V(20.5f, 20.5f));
                    return true;

                case GameMode.Hypocrisy:
                    // Balance scale: kept or broken?
                    p.MoveTo(V(12, 3)); p.LineTo(V(12, 20));
                    p.MoveTo(V(7, 21)); p.LineTo(V(17, 21));
                    p.MoveTo(V(4, 7)); p.LineTo(V(20, 7));
                    p.MoveTo(V(1.5f, 13)); p.LineTo(V(4, 7)); p.LineTo(V(6.5f, 13));
                    p.BezierCurveTo(V(6, 16.5f), V(2, 16.5f), V(1.5f, 13));
                    p.MoveTo(V(17.5f, 13)); p.LineTo(V(20, 7)); p.LineTo(V(22.5f, 13));
                    p.BezierCurveTo(V(22, 16.5f), V(18, 16.5f), V(17.5f, 13));
                    return true;

                case GameMode.Barometer:
                    // Chamber as a half ring split into blocs (one filled in DrawFills), with the majority mark
                    // standing up through the middle, like the Barómetro mockup.
                    HalfRing(p, 180f, 360f);
                    p.MoveTo(Ring(225f, InnerRing)); p.LineTo(Ring(225f, OuterRing));
                    p.MoveTo(Ring(300f, InnerRing)); p.LineTo(Ring(300f, OuterRing));
                    p.MoveTo(V(12, RingFloor - OuterRing - 3f)); p.LineTo(V(12, RingFloor - InnerRing));
                    return true;

                default:
                    return false;
            }
        }

        // Barómetro half ring on the 24×24 grid. Painter2D angles run clockwise from the right, so 180°–360° is the
        // upper half.
        const float RingFloor = 19f;
        const float OuterRing = 10f;
        const float InnerRing = 4.5f;

        Vector2 Ring(float degrees, float radius)
        {
            var radians = degrees * Mathf.Deg2Rad;
            return V(12 + radius * Mathf.Cos(radians), RingFloor + radius * Mathf.Sin(radians));
        }

        /// <summary>Closed band of the half ring between two angles.</summary>
        void HalfRing(Painter2D p, float from, float to)
        {
            p.MoveTo(Ring(from, OuterRing));
            p.Arc(V(12, RingFloor), S(OuterRing), Angle.Degrees(from), Angle.Degrees(to));
            p.LineTo(Ring(to, InnerRing));
            p.Arc(V(12, RingFloor), S(InnerRing), Angle.Degrees(to), Angle.Degrees(from), ArcDirection.CounterClockwise);
            p.ClosePath();
        }

        protected override void DrawFills(Painter2D p)
        {
            if (mode == GameMode.Barometer)
            {
                p.BeginPath();
                HalfRing(p, 180f, 225f);
                p.Fill();
                return;
            }
            if (mode != GameMode.Classic)
                return;
            p.BeginPath();
            p.Arc(V(12, 19.5f), S(1.4f), Angle.Degrees(0f), Angle.Degrees(360f));
            p.Fill();
        }
    }
}
