using Quiz29N.Data;
using UnityEngine.UIElements;

namespace Quiz29N.UI
{
    /// <summary>Line icon for each of the eight topics. Same stroke style for all of them.</summary>
    public class TopicIcon : LineIcon
    {
        readonly string topic;

        public TopicIcon(string topic) : base("topic-icon")
        {
            this.topic = topic;
        }

        protected override bool BuildPath(Painter2D p)
        {
            switch (topic)
            {
                case Topics.Housing:
                    // House: roof, walls and door.
                    p.MoveTo(V(3, 11)); p.LineTo(V(12, 3)); p.LineTo(V(21, 11));
                    p.MoveTo(V(5, 9.5f)); p.LineTo(V(5, 21)); p.LineTo(V(19, 21)); p.LineTo(V(19, 9.5f));
                    p.MoveTo(V(10, 21)); p.LineTo(V(10, 15)); p.LineTo(V(14, 15)); p.LineTo(V(14, 21));
                    return true;

                case Topics.Economy:
                    // Coin with a euro sign.
                    p.Arc(V(12, 12), S(9.5f), Angle.Degrees(0f), Angle.Degrees(360f));
                    p.MoveTo(V(15.5f, 8.8f));
                    p.Arc(V(13, 12), S(4.2f), Angle.Degrees(-50f), Angle.Degrees(50f), ArcDirection.CounterClockwise);
                    p.MoveTo(V(7, 10.5f)); p.LineTo(V(12.5f, 10.5f));
                    p.MoveTo(V(7, 13.5f)); p.LineTo(V(12.5f, 13.5f));
                    return true;

                case Topics.Employment:
                    // Briefcase.
                    p.MoveTo(V(3, 8)); p.LineTo(V(21, 8)); p.LineTo(V(21, 20)); p.LineTo(V(3, 20)); p.ClosePath();
                    p.MoveTo(V(9, 8)); p.LineTo(V(9, 5)); p.LineTo(V(15, 5)); p.LineTo(V(15, 8));
                    p.MoveTo(V(3, 13)); p.LineTo(V(21, 13));
                    return true;

                case Topics.Health:
                    // Medical cross.
                    p.MoveTo(V(9, 3)); p.LineTo(V(15, 3)); p.LineTo(V(15, 9)); p.LineTo(V(21, 9));
                    p.LineTo(V(21, 15)); p.LineTo(V(15, 15)); p.LineTo(V(15, 21)); p.LineTo(V(9, 21));
                    p.LineTo(V(9, 15)); p.LineTo(V(3, 15)); p.LineTo(V(3, 9)); p.LineTo(V(9, 9)); p.ClosePath();
                    return true;

                case Topics.Education:
                    // Graduation cap with tassel.
                    p.MoveTo(V(2, 9)); p.LineTo(V(12, 4)); p.LineTo(V(22, 9)); p.LineTo(V(12, 14)); p.ClosePath();
                    p.MoveTo(V(6, 11)); p.LineTo(V(6, 16)); p.LineTo(V(12, 19)); p.LineTo(V(18, 16)); p.LineTo(V(18, 11));
                    p.MoveTo(V(22, 9)); p.LineTo(V(22, 15));
                    return true;

                case Topics.Immigration:
                    // Globe: outline, equator and one meridian.
                    p.Arc(V(12, 12), S(9.5f), Angle.Degrees(0f), Angle.Degrees(360f));
                    p.MoveTo(V(2.5f, 12)); p.LineTo(V(21.5f, 12));
                    p.MoveTo(V(12, 2.5f));
                    p.BezierCurveTo(V(6.5f, 6), V(6.5f, 18), V(12, 21.5f));
                    p.BezierCurveTo(V(17.5f, 18), V(17.5f, 6), V(12, 2.5f));
                    return true;

                case Topics.Territorial:
                    // Folded map.
                    p.MoveTo(V(3, 6)); p.LineTo(V(9, 3)); p.LineTo(V(15, 6)); p.LineTo(V(21, 3));
                    p.LineTo(V(21, 18)); p.LineTo(V(15, 21)); p.LineTo(V(9, 18)); p.LineTo(V(3, 21)); p.ClosePath();
                    p.MoveTo(V(9, 3)); p.LineTo(V(9, 18));
                    p.MoveTo(V(15, 6)); p.LineTo(V(15, 21));
                    return true;

                case Topics.Environment:
                    // Leaf with its vein.
                    p.MoveTo(V(5, 19));
                    p.BezierCurveTo(V(4, 9), V(11, 4), V(20, 4));
                    p.BezierCurveTo(V(20, 13), V(15, 20), V(5, 19));
                    p.MoveTo(V(5, 19)); p.LineTo(V(14, 10));
                    return true;

                default:
                    return false;
            }
        }
    }
}
