using UnityEngine;
#if UNITY_IOS || UNITY_WEBGL
using System.Runtime.InteropServices;
#endif

namespace Quiz29N.Platform
{
    /// <summary>
    /// Shares a result through the native share sheet on Android and iOS. On the web it uses the Web Share API
    /// when the browser has it, otherwise it copies the text (with the link) to the clipboard.
    /// </summary>
    public static class ShareService
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")]
        static extern void _Quiz29N_Share(string text);
#endif
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        static extern void Quiz29N_ShareOrCopy(string text);
#endif

        /// <returns>True when the text was copied to the clipboard instead of opening a share sheet.</returns>
        public static bool Share(string text)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            using (var intentClass = new AndroidJavaClass("android.content.Intent"))
            using (var intent = new AndroidJavaObject("android.content.Intent"))
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            {
                intent.Call<AndroidJavaObject>("setAction", intentClass.GetStatic<string>("ACTION_SEND"));
                intent.Call<AndroidJavaObject>("setType", "text/plain");
                intent.Call<AndroidJavaObject>("putExtra", intentClass.GetStatic<string>("EXTRA_TEXT"), text);
                using (var chooser = intentClass.CallStatic<AndroidJavaObject>("createChooser", intent, "Compartir resultado"))
                    activity.Call("startActivity", chooser);
            }
            return false;
#elif UNITY_IOS && !UNITY_EDITOR
            _Quiz29N_Share(text);
            return false;
#elif UNITY_WEBGL && !UNITY_EDITOR
            Quiz29N_ShareOrCopy(text);
            return false;
#else
            GUIUtility.systemCopyBuffer = text;
            return true;
#endif
        }
    }
}
