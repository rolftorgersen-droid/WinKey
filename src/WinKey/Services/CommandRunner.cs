using System.ComponentModel;
using System.Diagnostics;
using WinKey.Models;

namespace WinKey.Services;

public static class CommandRunner
{
    private const int ErrorCancelled = 1223; // Användaren tryckte Nej i UAC-rutan

    /// <summary>Startar kommandot. Returnerar false om användaren avbröt UAC-frågan.</summary>
    public static bool Run(WinCommand cmd, bool forceAdmin = false)
    {
        bool admin = forceAdmin || cmd.RequiresAdmin;
        var psi = CreateStartInfo(cmd, admin);
        try
        {
            using var _ = Process.Start(psi);
            return true;
        }
        catch (Win32Exception ex) when (ex.NativeErrorCode == ErrorCancelled)
        {
            return false;
        }
    }

    private static ProcessStartInfo CreateStartInfo(WinCommand cmd, bool admin)
    {
        string command = Environment.ExpandEnvironmentVariables(cmd.Command.Trim());
        string args = Environment.ExpandEnvironmentVariables(cmd.Arguments?.Trim() ?? "");

        ProcessStartInfo psi = cmd.Kind switch
        {
            // cmd /k håller fönstret öppet så att man hinner läsa resultatet.
            // Miljövariabler (%USERPROFILE% osv) expanderas av cmd själv.
            CommandKind.Console => new ProcessStartInfo("cmd.exe",
                "/k " + (string.IsNullOrWhiteSpace(cmd.Arguments) ? cmd.Command : $"{cmd.Command} {cmd.Arguments}")),
            CommandKind.Folder => new ProcessStartInfo("explorer.exe", Quote(command)),
            _ => new ProcessStartInfo(command, args)
        };

        psi.UseShellExecute = true;
        psi.WorkingDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        // Utforskaren ska aldrig startas förhöjd – då öppnas den ändå som vanlig användare.
        if (admin && cmd.Kind != CommandKind.Folder)
            psi.Verb = "runas";

        return psi;
    }

    private static string Quote(string s) => s.Contains(' ') && !s.StartsWith('"') ? $"\"{s}\"" : s;
}
