using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace WinKey.Models;

/// <summary>Hur ett kommando ska startas.</summary>
public enum CommandKind
{
    /// <summary>Startas direkt via Windows (exe, .msc, .cpl, ms-settings: osv).</summary>
    Launch,
    /// <summary>Körs i ett kommandofönster som står kvar öppet (cmd /k).</summary>
    Console,
    /// <summary>Öppnar en mapp i Utforskaren (miljövariabler och shell: fungerar).</summary>
    Folder,
    /// <summary>Körs i ett PowerShell-fönster som står kvar öppet.</summary>
    PowerShell
}

public sealed class WinCommand : INotifyPropertyChanged
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    /// <summary>Program, fil, URI eller mapp som ska startas.</summary>
    public string Command { get; set; } = "";
    public string Arguments { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public CommandKind Kind { get; set; } = CommandKind.Launch;
    public bool RequiresAdmin { get; set; }
    public bool IsCustom { get; set; }

    /// <summary>Fråga som måste besvaras med Ja innan kommandot körs (t.ex. omstart). Null = ingen fråga.</summary>
    [JsonIgnore]
    public string? ConfirmText { get; init; }

    /// <summary>Det användaren skulle skriva i Kör-rutan (Win+R) eller i cmd.</summary>
    [JsonIgnore]
    public string DisplayCommand
    {
        get
        {
            if (Kind == CommandKind.PowerShell)
                return string.IsNullOrWhiteSpace(Arguments) ? Command : $"{Command} {Arguments}";
            if (Kind == CommandKind.Launch &&
                Command.Equals("control.exe", StringComparison.OrdinalIgnoreCase) &&
                Arguments.EndsWith(".cpl", StringComparison.OrdinalIgnoreCase))
                return Arguments; // t.ex. ncpa.cpl
            return string.IsNullOrWhiteSpace(Arguments) ? Command : $"{Command} {Arguments}";
        }
    }

    [JsonIgnore]
    public string Glyph => Categories.GlyphFor(Category);

    private bool _isFavorite;
    [JsonIgnore]
    public bool IsFavorite
    {
        get => _isFavorite;
        set { if (_isFavorite != value) { _isFavorite = value; OnPropertyChanged(); } }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
