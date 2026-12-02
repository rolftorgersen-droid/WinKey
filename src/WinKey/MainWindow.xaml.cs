using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Threading;
using WinKey.Data;
using WinKey.Models;
using WinKey.Services;

namespace WinKey;

public partial class MainWindow : Window
{
    private readonly SettingsStore _store = new();
    private readonly ObservableCollection<NavEntry> _nav = [];
    private readonly ObservableCollection<WinCommand> _items = [];
    private readonly DispatcherTimer _statusTimer = new() { Interval = TimeSpan.FromSeconds(6) };
    private List<WinCommand> _visible = [];

    public MainWindow()
    {
        InitializeComponent();

        _store.Load();
        foreach (var c in AllCommands)
            c.IsFavorite = _store.Data.Favorites.Contains(c.Id);

        Title = $"WinKey {AppInfo.Version}";
        SidebarVersion.Text = $"v{AppInfo.Version}";
        AboutVersion.Text = $"Version {AppInfo.Version}";
        DataFolderText.Text = SettingsStore.Folder;

        if (AppInfo.IsAdmin)
        {
            AdminIcon.Text = "\uEA18";
            AdminIcon.Foreground = (System.Windows.Media.Brush)FindResource("Shield");
            AdminText.Text = "Körs som administratör";
        }

        BuildNav();
        NavList.ItemsSource = _nav;
        CardList.ItemsSource = _items;

        _statusTimer.Tick += (_, _) => { _statusTimer.Stop(); StatusText.Text = "Klar"; };

        // Starta på Favoriter om det finns några, annars Alla verktyg.
        NavList.SelectedItem = _store.Data.Favorites.Count > 0
            ? _nav.First(n => n.Key == NavEntry.FavoritesKey)
            : _nav.First(n => n.Key == NavEntry.AllKey);

        SourceInitialized += (_, _) => UseDarkTitleBar();
    }

    private IEnumerable<WinCommand> AllCommands => CommandCatalog.All.Concat(_store.Data.CustomCommands);

    private WinCommand? FindById(string id) => AllCommands.FirstOrDefault(c => c.Id == id);

    // ─────────────────────────── Navigering ───────────────────────────

    private void BuildNav()
    {
        _nav.Add(new NavEntry(NavEntry.FavoritesKey, "Favoriter", "\uE734"));
        _nav.Add(new NavEntry(NavEntry.RecentKey, "Senast använda", "\uE81C"));
        _nav.Add(new NavEntry(NavEntry.AllKey, "Alla verktyg", "\uE8FD"));
        foreach (var cat in Categories.BuiltIn)
            _nav.Add(new NavEntry(cat, cat, Categories.GlyphFor(cat)));
        _nav.Add(new NavEntry(Categories.Custom, Categories.Custom, "\uE70F"));
        _nav.Add(new NavEntry(NavEntry.AboutKey, "Om WinKey", "\uE946"));
        UpdateCounts();
    }

    private void UpdateCounts()
    {
        foreach (var n in _nav)
        {
            n.Count = n.Key switch
            {
                NavEntry.FavoritesKey => AllCommands.Count(c => c.IsFavorite),
                NavEntry.RecentKey => 0,
                NavEntry.AllKey => AllCommands.Count(),
                NavEntry.AboutKey => 0,
                _ => AllCommands.Count(c => c.Category == n.Key)
            };
        }
    }

    private NavEntry? CurrentNav => NavList.SelectedItem as NavEntry;

    private void NavList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CurrentNav is null) return;
        if (SearchBox.Text.Length > 0)
            SearchBox.Text = ""; // triggar Refresh via TextChanged
        else
            Refresh();
        CardScroller.ScrollToTop();
    }

    private void Refresh()
    {
        var nav = CurrentNav;
        string query = SearchBox.Text.Trim();
        bool about = query.Length == 0 && nav?.Key == NavEntry.AboutKey;

        AboutPanel.Visibility = about ? Visibility.Visible : Visibility.Collapsed;
        CardScroller.Visibility = about ? Visibility.Collapsed : Visibility.Visible;
        AddButton.Visibility = query.Length == 0 && nav?.Key == Categories.Custom ? Visibility.Visible : Visibility.Collapsed;

        if (about)
        {
            PageTitle.Text = "Om WinKey";
            PageSubtitle.Text = "";
            EmptyPanel.Visibility = Visibility.Collapsed;
            CountText.Text = "";
            return;
        }

        string emptyText;
        string emptyIcon = "\uE721";

        if (query.Length > 0)
        {
            _visible = Search(query).ToList();
            PageTitle.Text = "Sökresultat";
            PageSubtitle.Text = $"”{query}” i alla kategorier – Enter startar första träffen";
            emptyText = "Inga verktyg matchar sökningen.";
        }
        else
        {
            switch (nav?.Key)
            {
                case NavEntry.FavoritesKey:
                    _visible = _store.Data.Favorites.Select(FindById).OfType<WinCommand>().ToList();
                    PageTitle.Text = "Favoriter";
                    PageSubtitle.Text = "Dina mest använda verktyg";
                    emptyIcon = "\uE734";
                    emptyText = "Inga favoriter ännu.\nKlicka på stjärnan på ett kort för att lägga till det här.";
                    break;
                case NavEntry.RecentKey:
                    _visible = _store.Data.Recent.Select(FindById).OfType<WinCommand>().ToList();
                    PageTitle.Text = "Senast använda";
                    PageSubtitle.Text = $"De {SettingsStore.MaxRecent} senaste verktygen du startat";
                    emptyIcon = "\uE81C";
                    emptyText = "Du har inte startat något verktyg ännu.";
                    break;
                case Categories.Custom:
                    _visible = _store.Data.CustomCommands.ToList();
                    PageTitle.Text = Categories.Custom;
                    PageSubtitle.Text = "Egna program, skript och kommandon";
                    emptyIcon = "\uE70F";
                    emptyText = "Här kan du lägga till egna program, skript eller kommandon.\nKlicka på ”Lägg till kommando”.";
                    break;
                case NavEntry.AllKey or null:
                    _visible = AllCommands.OrderBy(c => c.Name, StringComparer.CurrentCulture).ToList();
                    PageTitle.Text = "Alla verktyg";
                    PageSubtitle.Text = "Alla inbyggda verktyg och dina egna kommandon";
                    emptyText = "";
                    break;
                default:
                    _visible = AllCommands.Where(c => c.Category == nav!.Key).ToList();
                    PageTitle.Text = nav!.Title;
                    PageSubtitle.Text = SubtitleFor(nav!.Key);
                    emptyText = "";
                    break;
            }
        }

        _items.Clear();
        foreach (var c in _visible) _items.Add(c);

        EmptyPanel.Visibility = _visible.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        EmptyText.Text = emptyText;
        EmptyIcon.Text = emptyIcon;
        CountText.Text = _visible.Count == 1 ? "1 verktyg" : $"{_visible.Count} verktyg";
    }

    private static string SubtitleFor(string category) => category switch
    {
        Categories.Consoles => "Hanteringskonsoler (.msc) – samma som i Datorhantering",
        Categories.SystemTools => "Inbyggda program för system, felsökning och tillgänglighet",
        Categories.ControlPanel => "Klassiska kontrollpanelsobjekt (.cpl)",
        Categories.Network => "Fjärrskrivbord och nätverkskommandon – resultatet visas i ett kommandofönster",
        Categories.Repair => "Reparera Windows, kontrollera disk och skapa rapporter",
        Categories.Settings => "Genvägar direkt till rätt sida i appen Inställningar",
        Categories.Folders => "Specialmappar och dolda platser i Windows",
        _ => ""
    };

    private IEnumerable<WinCommand> Search(string query)
    {
        var words = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return AllCommands
            .Select(c => (cmd: c, score: Score(c, words)))
            .Where(x => x.score > 0)
            .OrderByDescending(x => x.score)
            .ThenBy(x => x.cmd.Name, StringComparer.CurrentCulture)
            .Select(x => x.cmd);
    }

    /// <summary>Alla ord måste finnas någonstans. Träff i namn/kommando väger tyngst.</summary>
    private static int Score(WinCommand c, string[] words)
    {
        const StringComparison ic = StringComparison.CurrentCultureIgnoreCase;
        int total = 0;
        foreach (var w in words)
        {
            int s = 0;
            if (c.Name.StartsWith(w, ic) || c.DisplayCommand.StartsWith(w, ic)) s = 10;
            else if (c.Name.Contains(w, ic) || c.DisplayCommand.Contains(w, ic)) s = 6;
            else if (c.Category.Contains(w, ic)) s = 3;
            else if (c.Description.Contains(w, ic)) s = 2;
            if (s == 0) return 0;
            total += s;
        }
        return total;
    }

    // ─────────────────────────── Sök ───────────────────────────

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        SearchHint.Visibility = SearchBox.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        Refresh();
    }

    private void SearchBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && _visible.Count > 0 && SearchBox.Text.Trim().Length > 0)
        {
            Run(_visible[0], forceAdmin: Keyboard.Modifiers.HasFlag(ModifierKeys.Control));
            e.Handled = true;
        }
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F && Keyboard.Modifiers == ModifierKeys.Control)
        {
            SearchBox.Focus();
            SearchBox.SelectAll();
            e.Handled = true;
        }
        else if (e.Key == Key.Escape && SearchBox.Text.Length > 0)
        {
            SearchBox.Text = "";
            e.Handled = true;
        }
        else if (!SearchBox.IsKeyboardFocused && Keyboard.Modifiers == ModifierKeys.None &&
                 e.Key is >= Key.A and <= Key.Z)
        {
            // Börja skriva var som helst i fönstret så hamnar texten i sökrutan.
            SearchBox.Focus();
        }
    }

    // ─────────────────────────── Starta ───────────────────────────

    private void Run(WinCommand cmd, bool forceAdmin = false)
    {
        try
        {
            if (CommandRunner.Run(cmd, forceAdmin))
            {
                _store.AddRecent(cmd.Id);
                SetStatus($"Startade {cmd.Name}  ({cmd.DisplayCommand})");
                if (CurrentNav?.Key == NavEntry.RecentKey && SearchBox.Text.Length == 0) Refresh();
            }
            else
            {
                SetStatus($"{cmd.Name}: avbrutet – administratörsbehörighet gavs inte.");
            }
        }
        catch (Exception ex)
        {
            SetStatus($"Kunde inte starta {cmd.Name}.");
            MessageBox.Show(this,
                $"Det gick inte att starta ”{cmd.Name}”.\n\n{ex.Message}\n\n" +
                "Vissa verktyg (t.ex. gpedit.msc, secpol.msc och lusrmgr.msc) finns bara i Windows Pro, Enterprise och Education.",
                "WinKey", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void SetStatus(string text)
    {
        StatusText.Text = text;
        _statusTimer.Stop();
        _statusTimer.Start();
    }

    private static WinCommand? CommandFrom(object sender) => (sender as FrameworkElement)?.DataContext as WinCommand;

    private void Card_Click(object sender, MouseButtonEventArgs e)
    {
        if (CommandFrom(sender) is { } cmd) Run(cmd);
    }

    private void Menu_Run(object sender, RoutedEventArgs e)
    {
        if (CommandFrom(sender) is { } cmd) Run(cmd);
    }

    private void Menu_RunAdmin(object sender, RoutedEventArgs e)
    {
        if (CommandFrom(sender) is { } cmd) Run(cmd, forceAdmin: true);
    }

    // ─────────────────────────── Favoriter / kopiera ───────────────────────────

    private void ToggleFavorite(WinCommand cmd)
    {
        cmd.IsFavorite = !cmd.IsFavorite;
        _store.SetFavorite(cmd.Id, cmd.IsFavorite);
        UpdateCounts();
        SetStatus(cmd.IsFavorite ? $"{cmd.Name} lades till i favoriter." : $"{cmd.Name} togs bort från favoriter.");
        if (CurrentNav?.Key == NavEntry.FavoritesKey && SearchBox.Text.Length == 0) Refresh();
    }

    private void Favorite_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (CommandFrom(sender) is { } cmd) ToggleFavorite(cmd);
    }

    private void Menu_Favorite(object sender, RoutedEventArgs e)
    {
        if (CommandFrom(sender) is { } cmd) ToggleFavorite(cmd);
    }

    private void CopyCommand(WinCommand cmd)
    {
        try
        {
            Clipboard.SetText(cmd.DisplayCommand);
            SetStatus($"Kopierade: {cmd.DisplayCommand}");
        }
        catch
        {
            SetStatus("Urklipp är upptaget – försök igen.");
        }
    }

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (CommandFrom(sender) is { } cmd) CopyCommand(cmd);
    }

    private void Menu_Copy(object sender, RoutedEventArgs e)
    {
        if (CommandFrom(sender) is { } cmd) CopyCommand(cmd);
    }

    // ─────────────────────────── Egna kommandon ───────────────────────────

    private void AddCustom_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new EditCommandWindow(null) { Owner = this };
        if (dlg.ShowDialog() != true) return;

        _store.Data.CustomCommands.Add(dlg.Result);
        _store.Save();
        UpdateCounts();
        Refresh();
        SetStatus($"{dlg.Result.Name} lades till.");
    }

    private void Menu_Edit(object sender, RoutedEventArgs e)
    {
        if (CommandFrom(sender) is not { IsCustom: true } cmd) return;
        var dlg = new EditCommandWindow(cmd) { Owner = this };
        if (dlg.ShowDialog() != true) return;

        _store.Save();
        Refresh();
        SetStatus($"{cmd.Name} sparades.");
    }

    private void Menu_Delete(object sender, RoutedEventArgs e)
    {
        if (CommandFrom(sender) is not { IsCustom: true } cmd) return;
        if (MessageBox.Show(this, $"Ta bort ”{cmd.Name}”?", "WinKey",
                MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

        _store.Data.CustomCommands.Remove(cmd);
        _store.Data.Favorites.Remove(cmd.Id);
        _store.Data.Recent.Remove(cmd.Id);
        _store.Save();
        UpdateCounts();
        Refresh();
        SetStatus($"{cmd.Name} togs bort.");
    }

    private void OpenDataFolder_Click(object sender, RoutedEventArgs e)
    {
        System.IO.Directory.CreateDirectory(SettingsStore.Folder);
        Process.Start(new ProcessStartInfo("explorer.exe", $"\"{SettingsStore.Folder}\"") { UseShellExecute = true });
    }

    // ─────────────────────────── Mörk titelrad ───────────────────────────

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    private void UseDarkTitleBar()
    {
        try
        {
            var hwnd = new WindowInteropHelper(this).Handle;
            int on = 1;
            DwmSetWindowAttribute(hwnd, 20, ref on, sizeof(int)); // DWMWA_USE_IMMERSIVE_DARK_MODE
        }
        catch { /* äldre Windows – ignorera */ }
    }
}
