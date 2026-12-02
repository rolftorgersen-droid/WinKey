using System.Windows;
using Microsoft.Win32;
using WinKey.Models;
using WinKey.Services;

namespace WinKey;

public partial class EditCommandWindow : Window
{
    private readonly WinCommand? _existing;

    /// <summary>Det nya eller redigerade kommandot när dialogen stängs med Spara.</summary>
    public WinCommand Result { get; private set; } = new();

    public EditCommandWindow(WinCommand? existing)
    {
        InitializeComponent();
        _existing = existing;

        if (existing is not null)
        {
            Title = "Redigera kommando";
            Heading.Text = "Redigera kommando";
            NameBox.Text = existing.Name;
            KindBox.SelectedIndex = (int)existing.Kind;
            CommandBox.Text = existing.Command;
            ArgsBox.Text = existing.Arguments;
            DescBox.Text = existing.Description;
            AdminBox.IsChecked = existing.RequiresAdmin;
        }

        Loaded += (_, _) => NameBox.Focus();
    }

    private WinCommand? BuildFromFields()
    {
        string name = NameBox.Text.Trim();
        string command = CommandBox.Text.Trim();
        if (name.Length == 0) return ShowError("Ange ett namn.");
        if (command.Length == 0) return ShowError("Ange ett kommando, program eller en mapp.");
        ErrorText.Visibility = Visibility.Collapsed;

        return new WinCommand
        {
            Id = _existing?.Id ?? "custom-" + Guid.NewGuid().ToString("N")[..10],
            Name = name,
            Command = command,
            Arguments = ArgsBox.Text.Trim(),
            Description = DescBox.Text.Trim(),
            Kind = (CommandKind)Math.Max(0, KindBox.SelectedIndex),
            RequiresAdmin = AdminBox.IsChecked == true,
            Category = Categories.Custom,
            IsCustom = true
        };
    }

    private WinCommand? ShowError(string text)
    {
        ErrorText.Text = text;
        ErrorText.Visibility = Visibility.Visible;
        return null;
    }

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        if (KindBox.SelectedIndex == (int)CommandKind.Folder)
        {
            var folder = new OpenFolderDialog { Title = "Välj mapp" };
            if (folder.ShowDialog(this) == true) CommandBox.Text = folder.FolderName;
            return;
        }

        var dlg = new OpenFileDialog
        {
            Title = "Välj program eller fil",
            Filter = "Program och skript|*.exe;*.bat;*.cmd;*.ps1;*.msc;*.cpl;*.lnk|Alla filer|*.*"
        };
        if (dlg.ShowDialog(this) != true) return;

        CommandBox.Text = dlg.FileName;
        if (NameBox.Text.Trim().Length == 0)
            NameBox.Text = System.IO.Path.GetFileNameWithoutExtension(dlg.FileName);
    }

    private void Test_Click(object sender, RoutedEventArgs e)
    {
        if (BuildFromFields() is not { } cmd) return;
        try
        {
            if (!CommandRunner.Run(cmd))
                ShowError("Avbrutet – administratörsbehörighet gavs inte.");
        }
        catch (Exception ex)
        {
            ShowError("Gick inte att starta: " + ex.Message);
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (BuildFromFields() is not { } cmd) return;

        if (_existing is not null)
        {
            // Uppdatera befintligt objekt så att favoriter/senast använda följer med.
            _existing.Name = cmd.Name;
            _existing.Command = cmd.Command;
            _existing.Arguments = cmd.Arguments;
            _existing.Description = cmd.Description;
            _existing.Kind = cmd.Kind;
            _existing.RequiresAdmin = cmd.RequiresAdmin;
            Result = _existing;
        }
        else
        {
            Result = cmd;
        }

        DialogResult = true;
    }
}
