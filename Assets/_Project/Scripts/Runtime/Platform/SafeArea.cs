using UnityEngine;
using UnityEngine.UIElements;

namespace Quiz29N.Platform
{
    /// <summary>Pads the root UI Toolkit container so content avoids the notch and the Dynamic Island.</summary>
    public static class SafeArea
    {
        public static void Apply(VisualElement root)
        {
            if (root?.panel == null)
                return;

            var safe = Screen.safeArea;
            // Screen space has y up; panel space has y down.
            var topLeft = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(safe.xMin, Screen.height - safe.yMax));
            var bottomRight = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(Screen.width - safe.xMax, safe.yMin));

            root.style.paddingLeft = topLeft.x;
            root.style.paddingTop = topLeft.y;
            root.style.paddingRight = bottomRight.x;
            root.style.paddingBottom = bottomRight.y;
        }
    }
}
