using UnityEngine;
using UnityEngine.UIElements;

namespace Quiz29N.UI
{
    /// <summary>✓ / ✗ drawn as vectors, so it does not depend on the font having those glyphs.</summary>
    public class IconElement : VisualElement
    {
        public enum Kind
        {
            None,
            Check,
            Cross,
        }

        Kind kind;
        Color color = Color.white;

        public IconElement()
        {
            AddToClassList("icon");
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }

        public void Set(Kind newKind, Color newColor)
        {
            kind = newKind;
            color = newColor;
            MarkDirtyRepaint();
        }

        void Draw(MeshGenerationContext ctx)
        {
            var r = contentRect;
            if (kind == Kind.None || r.width <= 0 || r.height <= 0)
                return;

            var p = ctx.painter2D;
            p.strokeColor = color;
            p.lineWidth = Mathf.Max(2f, r.width * 0.16f);
            p.lineCap = LineCap.Round;
            p.lineJoin = LineJoin.Round;
            p.BeginPath();
            if (kind == Kind.Check)
            {
                p.MoveTo(new Vector2(r.width * 0.18f, r.height * 0.55f));
                p.LineTo(new Vector2(r.width * 0.42f, r.height * 0.78f));
                p.LineTo(new Vector2(r.width * 0.84f, r.height * 0.26f));
            }
            else
            {
                p.MoveTo(new Vector2(r.width * 0.24f, r.height * 0.24f));
                p.LineTo(new Vector2(r.width * 0.76f, r.height * 0.76f));
                p.MoveTo(new Vector2(r.width * 0.76f, r.height * 0.24f));
                p.LineTo(new Vector2(r.width * 0.24f, r.height * 0.76f));
            }
            p.Stroke();
        }
    }
}
