namespace WinKey.Models;

/// <summary>Kategorinamn och ikoner (Segoe Fluent Icons / Segoe MDL2 Assets).</summary>
public static class Categories
{
    public const string Consoles = "Konsoler (MSC)";
    public const string SystemTools = "Systemverktyg";
    public const string ControlPanel = "Kontrollpanelen";
    public const string Network = "Nätverk & fjärr";
    public const string Repair = "Underhåll & reparation";
    public const string Settings = "Windows-inställningar";
    public const string Folders = "Mappar";
    public const string PowerShell = "PowerShell & winget";
    public const string Custom = "Egna kommandon";

    public static readonly string[] BuiltIn =
        [Consoles, SystemTools, ControlPanel, Network, Repair, PowerShell, Settings, Folders];

    public static string GlyphFor(string category) => category switch
    {
        Consoles => "\uE7F4",      // TVMonitor
        SystemTools => "\uE770",        // System
        ControlPanel => "\uE713",  // Settings
        Network => "\uE968",       // Network
        Repair => "\uE90F",        // Repair
        Settings => "\uE115",      // Setting (kugghjul)
        Folders => "\uE8B7",       // Folder
        PowerShell => "\uE756",    // CommandPrompt
        Custom => "\uE710",        // Add
        _ => "\uE756"              // CommandPrompt
    };
}
