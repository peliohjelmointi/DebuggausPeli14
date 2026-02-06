using UnityEngine;

public static class Settings
{
    public static bool DebugEnabled = true;

    public static void Log(string message)
    {
        if (DebugEnabled)
            Debug.Log(message);
    }

}
