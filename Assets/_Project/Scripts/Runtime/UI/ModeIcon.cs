using Quiz29N.Game;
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
                    // Hexagon with a radar shape inside, like the Afinidad result chart.
                    p.MoveTo(V(12, 2.5f)); p.LineTo(V(20.5f, 7.25f)); p.LineTo(V(20.5f, 16.75f));
                    p.LineTo(V(12, 21.5f)); p.LineTo(V(3.5f, 16.75f)); p.LineTo(V(3.5f, 7.25f)); p.ClosePath();
                    p.MoveTo(V(12, 6.5f)); p.LineTo(V(17, 10)); p.LineTo(V(14.5f, 15.5f));
                    p.LineTo(V(12, 14)); p.LineTo(V(7, 15)); p.LineTo(V(9, 10)); p.ClosePath();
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

                default:
                    return false;
            }
        }

        protected override void DrawFills(Painter2D p)
        {
            if (mode != GameMode.Classic)
                return;
            p.BeginPath();
            p.Arc(V(12, 19.5f), S(1.4f), Angle.Degrees(0f), Angle.Degrees(360f));
            p.Fill();
        }
    }
}
