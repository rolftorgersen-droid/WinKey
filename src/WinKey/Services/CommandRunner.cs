using System.ComponentModel;
using System.Diagnostics;
using System.IO;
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

    /// <summary>
    /// Kör en fritt inskriven kommandorad, som Kör-rutan (Win+R).
    /// inConsole = kör i cmd-fönster som står kvar, så att man ser resultatet.
    /// </summary>
    public static bool RunLine(string line, bool inConsole, bool admin)
    {
        line = line.Trim();
        if (line.Length == 0) return true;

        WinCommand cmd;
        if (inConsole)
        {
            cmd = new WinCommand { Command = line, Kind = CommandKind.Console };
        }
        else
        {
            var (file, args) = SplitCommandLine(line);
            string expanded = Environment.ExpandEnvironmentVariables(file);
            cmd = Directory.Exists(expanded) && args.Length == 0
                ? new WinCommand { Command = file, Kind = CommandKind.Folder }
                : new WinCommand { Command = file, Arguments = args, Kind = CommandKind.Launch };
        }
        return Run(cmd, admin);
    }

    /// <summary>Delar upp "prog.exe arg1 arg2" eller "\"C:\Mapp med mellanslag\prog.exe\" arg".</summary>
    public static (string File, string Args) SplitCommandLine(string line)
    {
        line = line.Trim();
        if (line.StartsWith('"'))
        {
            int end = line.IndexOf('"', 1);
            if (end > 0)
                return (line[1..end], line[(end + 1)..].Trim());
            return (line.Trim('"'), "");
        }

        // Hela raden är en befintlig fil eller mapp (sökväg med mellanslag utan citattecken).
        string whole = Environment.ExpandEnvironmentVariables(line);
        if (File.Exists(whole) || Directory.Exists(whole))
            return (line, "");

        int space = line.IndexOf(' ');
        return space < 0 ? (line, "") : (line[..space], line[(space + 1)..].Trim());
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
            // -NoExit håller fönstret öppet. Dubbla citattecken skyddas för kommandoraden.
            CommandKind.PowerShell => new ProcessStartInfo("powershell.exe",
                "-NoExit -NoProfile -ExecutionPolicy Bypass -Command " +
                (string.IsNullOrWhiteSpace(cmd.Arguments) ? cmd.Command : $"{cmd.Command} {cmd.Arguments}").Replace("\"", "\\\"")),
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
