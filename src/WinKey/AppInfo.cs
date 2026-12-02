using System.Reflection;
using System.Security.Principal;

namespace WinKey;

public static class AppInfo
{
    /// <summary>Versionen från Directory.Build.props, t.ex. "1.0.0".</summary>
    public static string Version { get; } = ReadVersion();

    public static bool IsAdmin { get; } = CheckAdmin();

    private static string ReadVersion()
    {
        var v = Assembly.GetExecutingAssembly()
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion ?? "1.0.0";
        int plus = v.IndexOf('+');
        return plus >= 0 ? v[..plus] : v;
    }

    private static bool CheckAdmin()
    {
        try
        {
            using var id = WindowsIdentity.GetCurrent();
            return new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator);
        }
        catch { return false; }
    }
}
