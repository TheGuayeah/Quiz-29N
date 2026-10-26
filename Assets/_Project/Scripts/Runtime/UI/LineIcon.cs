using UnityEngine;
using UnityEngine.UIElements;

namespace Quiz29N.UI
{
    /// <summary>
    /// Base for the line icons (topics, game modes): drawn as vectors on a 24×24 grid, centered and scaled to
    /// the element, so they stay sharp at any size and do not depend on the font. Ink stroke by default.
    /// </summary>
    public abstract class LineIcon : VisualElement
    {
        Color color = Ui.Ink;
        float scale;
        Vector2 origin;

        protected LineIcon(string ussClass)
        {
            AddToClassList("line-icon");
            AddToClassList(ussClass);
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
        }

        public void SetColor(Color newColor)
        {
            color = newColor;
            MarkDirtyRepaint();
        }

        /// <summary>Point on the 24×24 grid, in element coordinates.</summary>
        protected Vector2 V(float x, float y) => origin + new Vector2(x, y) * scale;

        /// <summary>Length on the 24×24 grid, in element units.</summary>
        protected float S(float units) => units * scale;

        /// <summary>Adds the icon's path to <paramref name="p"/>, already begun. Returns false to draw nothing.</summary>
        protected abstract bool BuildPath(Painter2D p);

        /// <summary>Optional filled details drawn after the stroke (dots, etc.).</summary>
        protected virtual void DrawFills(Painter2D p)
        {
        }

        void Draw(MeshGenerationContext ctx)
        {
            var r = contentRect;
            if (r.width <= 0 || r.height <= 0)
                return;

            scale = Mathf.Min(r.width, r.height) / 24f;
            origin = new Vector2((r.width - 24f * scale) * 0.5f, (r.height - 24f * scale) * 0.5f);

            var p = ctx.painter2D;
            p.strokeColor = color;
            p.fillColor = color;
            p.lineWidth = S(2f);
            p.lineCap = LineCap.Round;
            p.lineJoin = LineJoin.Round;
            p.BeginPath();
            if (!BuildPath(p))
                return;
            p.Stroke();
            DrawFills(p);
        }
    }
}
