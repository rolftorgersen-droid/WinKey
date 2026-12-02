using Microsoft.Win32;

namespace WinKey.Services;

/// <summary>Start med Windows via HKCU\...\Run (kräver inte administratör).</summary>
public static class StartupManager
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "WinKey";

    /// <summary>Argument som gör att WinKey startar dolt i systemfältet.</summary>
    public const string TrayArg = "--tray";

    private static string ExePath => Environment.ProcessPath ?? "";

    public static bool IsEnabled
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(ValueName) is string v && v.Length > 0;
        }
    }

    public static void SetEnabled(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKey);
        if (enabled)
            key.SetValue(ValueName, $"\"{ExePath}\" {TrayArg}");
        else if (key.GetValue(ValueName) is not null)
            key.DeleteValue(ValueName);
    }

    /// <summary>Om exe-filen flyttats: uppdatera sökvägen i registret.</summary>
    public static void RefreshPathIfEnabled()
    {
        try { if (IsEnabled) SetEnabled(true); } catch { }
    }
}
