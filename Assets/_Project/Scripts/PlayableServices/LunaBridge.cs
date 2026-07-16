using System;
using System.Reflection;

public static class LunaBridge
{
    public static void Track(string eventName)
    {
        if (string.IsNullOrWhiteSpace(eventName))
        {
            return;
        }

        //TryInvokeTrackingEvent(eventName);
    }

    public static void InstallPlayable()
    {
        TryInvokeInstall();
    }

    // private static void TryInvokeTrackingEvent(string eventName)
    // {
    //     Type trackingType = Type.GetType("Luna.Tracking, Assembly-CSharp")
    //         ?? Type.GetType("Luna.Tracking");

    //     if (trackingType == null)
    //     {
    //         return;
    //     }

    //     MethodInfo method = trackingType.GetMethod("Event", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(string) }, null);
    //     method?.Invoke(null, new object[] { eventName });
    // }

    private static void TryInvokeInstall()
    {
        Type playableType = Type.GetType("Luna.Playable, Assembly-CSharp")
            ?? Type.GetType("Luna.Playable");

        if (playableType == null)
        {
            return;
        }

        MethodInfo method = playableType.GetMethod("Install", BindingFlags.Public | BindingFlags.Static);
        method?.Invoke(null, Array.Empty<object>());
    }
}
