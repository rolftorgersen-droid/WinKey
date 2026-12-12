using System.IO;
using System.Text.Json;
using WinKey.Models;

namespace WinKey.Services;

public sealed class UserData
{
    public List<string> Favorites { get; set; } = [];
    public List<string> Recent { get; set; } = [];
    public List<WinCommand> CustomCommands { get; set; } = [];

    /// <summary>Kommandon som körts i Kör-rutan, senaste först.</summary>
    public List<string> RunHistory { get; set; } = [];

    /// <summary>"cards" eller "list".</summary>
    public string ViewMode { get; set; } = "cards";

    /// <summary>Krysset stänger till systemfältet i stället för att avsluta.</summary>
    public bool CloseToTray { get; set; } = true;

    /// <summary>Win+Shift+K tar fram WinKey.</summary>
    public bool HotkeyEnabled { get; set; } = true;

    /// <summary>Sök efter nya versioner på rolfit.se en gång per dag.</summary>
    public bool AutoUpdateCheck { get; set; } = true;

    /// <summary>När WinKey senast sökte efter uppdateringar (UTC).</summary>
    public DateTime? LastUpdateCheck { get; set; }

    /// <summary>Har användaren fått info om att WinKey ligger kvar i systemfältet?</summary>
    public bool TrayHintShown { get; set; }
}

/// <summary>Sparar favoriter, senast använda och egna kommandon i %APPDATA%\WinKey\settings.json.</summary>
public sealed class SettingsStore
{
    public const int MaxRecent = 12;

    private static readonly JsonSerializerOptions Json = new() { WriteIndented = true };

    public static string Folder { get; } =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WinKey");

    private static string FilePath => Path.Combine(Folder, "settings.json");

    public UserData Data { get; private set; } = new();

    public void Load()
    {
        try
        {
            if (File.Exists(FilePath))
                Data = JsonSerializer.Deserialize<UserData>(File.ReadAllText(FilePath), Json) ?? new UserData();
        }
        catch
        {
            // Trasig fil – spara undan den och börja om.
            try { File.Copy(FilePath, FilePath + ".trasig", overwrite: true); } catch { }
            Data = new UserData();
        }

        foreach (var c in Data.CustomCommands)
        {
            c.IsCustom = true;
            c.Category = Categories.Custom;
        }
    }

    public void Save()
    {
        Directory.CreateDirectory(Folder);
        string tmp = FilePath + ".tmp";
        File.WriteAllText(tmp, JsonSerializer.Serialize(Data, Json));
        File.Move(tmp, FilePath, overwrite: true);
    }

    public void AddRecent(string id)
    {
        Data.Recent.Remove(id);
        Data.Recent.Insert(0, id);
        if (Data.Recent.Count > MaxRecent)
            Data.Recent.RemoveRange(MaxRecent, Data.Recent.Count - MaxRecent);
        Save();
    }

    public const int MaxRunHistory = 25;

    public void AddRunHistory(string commandLine)
    {
        Data.RunHistory.RemoveAll(h => h.Equals(commandLine, StringComparison.OrdinalIgnoreCase));
        Data.RunHistory.Insert(0, commandLine);
        if (Data.RunHistory.Count > MaxRunHistory)
            Data.RunHistory.RemoveRange(MaxRunHistory, Data.RunHistory.Count - MaxRunHistory);
        Save();
    }

    public void SetFavorite(string id, bool favorite)
    {
        Data.Favorites.Remove(id);
        if (favorite) Data.Favorites.Add(id);
        Save();
    }
}
