using System.Runtime.InteropServices;

public static class PlatformInfo
{
    public static string CurrentPlatform { get; private set; }

    public static void Initialize()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            CurrentPlatform = "Windows";
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            CurrentPlatform = "Linux";
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            CurrentPlatform = "MacOS";
        }
        else
        {
            CurrentPlatform = "Unknown";
        }
    }
}