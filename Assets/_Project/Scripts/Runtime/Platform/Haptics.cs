using UnityEngine;

namespace Quiz29N.Platform
{
    /// <summary>Short vibration on hit or miss, mobile only. Can be turned off in settings.</summary>
    public static class Haptics
    {
        public static bool Enabled = true;

        public static void Pulse()
        {
            if (!Enabled)
                return;
#if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
#endif
        }
    }
}
