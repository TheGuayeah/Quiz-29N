using UnityEngine;
using UnityEngine.UIElements;

namespace Quiz29N.UI
{
    /// <summary>Night-blue background with light rays (USS cannot draw gradients or rays).</summary>
    public class RaysBackground : VisualElement
    {
        const int RayCount = 18;
        static readonly Color RayColor = new Color32(0x26, 0x34, 0x5A, 0xFF);

        public RaysBackground()
        {
            AddToClassList("rays");
            pickingMode = PickingMode.Ignore;
            generateVisualContent += Draw;
            RegisterCallback<GeometryChangedEvent>(_ => MarkDirtyRepaint());
        }

        void Draw(MeshGenerationContext ctx)
        {
            var r = contentRect;
            if (r.width <= 0 || r.height <= 0)
                return;

            var p = ctx.painter2D;
            var center = new Vector2(r.width * 0.5f, r.height * 0.3f);
            var radius = Mathf.Max(r.width, r.height) * 1.5f;
            p.fillColor = RayColor;
            for (var i = 0; i < RayCount; i += 2)
            {
                var a0 = i * Mathf.PI * 2f / RayCount;
                var a1 = (i + 1) * Mathf.PI * 2f / RayCount;
                p.BeginPath();
                p.MoveTo(center);
                p.LineTo(center + new Vector2(Mathf.Cos(a0), Mathf.Sin(a0)) * radius);
                p.LineTo(center + new Vector2(Mathf.Cos(a1), Mathf.Sin(a1)) * radius);
                p.ClosePath();
                p.Fill();
            }
        }
    }
}
