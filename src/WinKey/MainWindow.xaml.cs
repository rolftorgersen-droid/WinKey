using System.Collections.ObjectModel;
using System.ComponentModel;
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
    private const string RunKey = "run";
    private const string BatteryKey = "battery";

    private readonly SettingsStore _store = new();
    private readonly ObservableCollection<NavEntry> _nav = [];
    private readonly ObservableCollection<WinCommand> _items = [];
    private readonly ObservableCollection<string> _history = [];
    private readonly DispatcherTimer _statusTimer = new() { Interval = TimeSpan.FromSeconds(6) };
    private readonly HotkeyService _hotkey = new();
    private readonly TrayIcon _tray;
    private List<WinCommand> _visible = [];
    private bool _exiting;
    private bool _loadingOptions;
    private UpdateInfo? _availableUpdate;
    private bool _updating;

    public MainWindow() : this(false) { }

    public MainWindow(bool startHidden)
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
        HistoryList.ItemsSource = _history;
        foreach (var h in _store.Data.RunHistory) _history.Add(h);
        ApplyViewMode(_store.Data.ViewMode, save: false);
        LoadOptions();

        UpdateCurrent.Text = $"Du har version {AppInfo.Version}.";
        string changelog = UpdateService.ChangelogToText(UpdateService.ReadEmbeddedChangelog());
        ChangelogText.Text = changelog.Length > 0 ? changelog : "Versionshistoriken finns på rolfit.se/program/winkey/.";

        _statusTimer.Tick += (_, _) => { _statusTimer.Stop(); StatusText.Text = "Klar"; };

        // Systemfältet
        _tray = new TrayIcon(
            () => _store.Data.Favorites.Select(FindById).OfType<WinCommand>(),
            () => _store.Data.Recent.Select(FindById).OfType<WinCommand>(),
            cmd => Run(cmd));
        _tray.ShowRequested += ShowFromTray;
        _tray.ExitRequested += ExitApp;

        // Snabbtangent
        _hotkey.Pressed += ToggleFromHotkey;
        SourceInitialized += (_, _) =>
        {
            UseDarkTitleBar();
            RegisterHotkey();
        };
        if (startHidden)
            new WindowInteropHelper(this).EnsureHandle(); // så att snabbtangenten fungerar utan att fönstret visats

        StartupManager.RefreshPathIfEnabled();

        // Automatisk sökning efter uppdateringar en stund efter start (stör inte uppstarten).
        var updateDelay = new DispatcherTimer { Interval = TimeSpan.FromSeconds(8) };
        updateDelay.Tick += async (_, _) =>
        {
            updateDelay.Stop();
            await AutoCheckForUpdatesAsync();
        };
        updateDelay.Start();

        // Starta på Favoriter om det finns några, annars Alla verktyg.
        NavList.SelectedItem = _store.Data.Favorites.Count > 0
            ? _nav.First(n => n.Key == NavEntry.FavoritesKey)
            : _nav.First(n => n.Key == NavEntry.AllKey);
    }

    private IEnumerable<WinCommand> AllCommands => CommandCatalog.All.Concat(_store.Data.CustomCommands);

    private WinCommand? FindById(string id) => AllCommands.FirstOrDefault(c => c.Id == id);

    // ─────────────────────────── Navigering ───────────────────────────

    private void BuildNav()
    {
        _nav.Add(new NavEntry(NavEntry.FavoritesKey, "Favoriter", "\uE734"));
        _nav.Add(new NavEntry(NavEntry.RecentKey, "Senast använda", "\uE81C"));
        _nav.Add(new NavEntry(NavEntry.AllKey, "Alla verktyg", "\uE8FD"));
        _nav.Add(new NavEntry(RunKey, "Kör kommando", "\uE768"));
        _nav.Add(new NavEntry(BatteryKey, "Batteri & ström", "\uE83F"));
        foreach (var cat in Categories.BuiltIn)
            _nav.Add(new NavEntry(cat, cat, Categories.GlyphFor(cat)));
        _nav.Add(new NavEntry(Categories.Custom, Categories.Custom, "\uE70F"));
        _nav.Add(new NavEntry(NavEntry.AboutKey, "Inställningar & om", "\uE946"));
        UpdateCounts();
    }

    private void UpdateCounts()
    {
        foreach (var n in _nav)
        {
            n.Count = n.Key switch
            {
                NavEntry.FavoritesKey => AllCommands.Count(c => c.IsFavorite),
                NavEntry.RecentKey or NavEntry.AboutKey or RunKey or BatteryKey => 0,
                NavEntry.AllKey => AllCommands.Count(),
                _ => AllCommands.Count(c => c.Category == n.Key)
            };
        }
    }

    private NavEntry? CurrentNav => NavList.SelectedItem as NavEntry;

    private void SelectNav(string key)
    {
        var entry = _nav.FirstOrDefault(n => n.Key == key);
        if (entry is null) return;
        if (NavList.SelectedItem == entry) Refresh();
        else NavList.SelectedItem = entry;
    }

    private void NavList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CurrentNav is null) return;
        if (SearchBox.Text.Length > 0)
            SearchBox.Text = ""; // triggar Refresh via TextChanged
        else
            Refresh();
        CardScroller.ScrollToTop();

        if (CurrentNav.Key == RunKey)
            Dispatcher.InvokeAsync(() => { RunBox.Focus(); RunBox.SelectAll(); }, DispatcherPriority.Input);
    }

    private void Refresh()
    {
        var nav = CurrentNav;
        string query = SearchBox.Text.Trim();
        bool about = query.Length == 0 && nav?.Key == NavEntry.AboutKey;
        bool run = query.Length == 0 && nav?.Key == RunKey;
        bool battery = query.Length == 0 && nav?.Key == BatteryKey;
        bool cards = !about && !run && !battery;

        AboutPanel.Visibility = about ? Visibility.Visible : Visibility.Collapsed;
        RunPanel.Visibility = run ? Visibility.Visible : Visibility.Collapsed;
        BatteryPanel.Visibility = battery ? Visibility.Visible : Visibility.Collapsed;
        if (battery && IsVisible) BatteryPanel.Start(); else BatteryPanel.Stop();
        CardScroller.Visibility = cards ? Visibility.Visible : Visibility.Collapsed;
        ViewSwitch.Visibility = cards ? Visibility.Visible : Visibility.Collapsed;
        AddButton.Visibility = query.Length == 0 && nav?.Key == Categories.Custom ? Visibility.Visible : Visibility.Collapsed;

        if (about || run || battery)
        {
            PageTitle.Text = about ? "Inställningar & om" : run ? "Kör kommando" : "Batteri & ström";
            PageSubtitle.Text = about ? ""
                : run ? "Som Win+R – men med historik och möjlighet att se resultatet"
                : "Laddning och urladdning live – uppdateras varannan sekund";
            EmptyPanel.Visibility = Visibility.Collapsed;
            CountText.Text = "";
            if (run) UpdateHistoryEmpty();
            return;
        }

        string emptyText;
        string emptyIcon = "\uE721";

        if (query.Length > 0)
        {
            _visible = Search(query).ToList();
            PageTitle.Text = "Sökresultat";
            PageSubtitle.Text = $"”{query}” i alla kategorier – Enter startar första träffen";
            emptyText = "Inga verktyg matchar sökningen.\nTryck Ctrl+R för att köra det som ett kommando.";
        }
        else
        {
            switch (nav?.Key)
            {
                case NavEntry.FavoritesKey:
                    _visible = _store.Data.Favorites.Select(FindById).OfType<WinCommand>().ToList();
                    PageTitle.Text = "Favoriter";
                    PageSubtitle.Text = "Dina mest använda verktyg – finns även i systemfältets meny";
                    emptyIcon = "\uE734";
                    emptyText = "Inga favoriter ännu.\nKlicka på stjärnan på ett verktyg för att lägga till det här.";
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
        Categories.PowerShell => "Färdiga PowerShell- och winget-kommandon – resultatet visas i ett fönster",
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

    // ─────────────────────────── Kort / lista ───────────────────────────

    private void ApplyViewMode(string mode, bool save = true)
    {
        bool list = mode == "list";
        CardList.ItemTemplate = (DataTemplate)FindResource(list ? "CommandRow" : "CommandCard");
        CardList.ItemsPanel = (ItemsPanelTemplate)FindResource(list ? "ListPanel" : "CardsPanel");
        CardsToggle.IsChecked = !list;
        ListToggle.IsChecked = list;

        if (save && _store.Data.ViewMode != (list ? "list" : "cards"))
        {
            _store.Data.ViewMode = list ? "list" : "cards";
            _store.Save();
        }
    }

    private void CardsToggle_Click(object sender, RoutedEventArgs e) => ApplyViewMode("cards");
    private void ListToggle_Click(object sender, RoutedEventArgs e) => ApplyViewMode("list");

    // ─────────────────────────── Sök och tangenter ───────────────────────────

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
        bool ctrl = Keyboard.Modifiers == ModifierKeys.Control;

        if (ctrl && e.Key == Key.F)
        {
            SearchBox.Focus();
            SearchBox.SelectAll();
            e.Handled = true;
        }
        else if (ctrl && e.Key == Key.R)
        {
            // Ta med söktexten till Kör-rutan om det inte fanns några träffar.
            string text = SearchBox.Text.Trim();
            SelectNav(RunKey);
            if (text.Length > 0 && _visible.Count == 0) RunBox.Text = text;
            e.Handled = true;
        }
        else if (ctrl && (e.Key == Key.D1 || e.Key == Key.NumPad1))
        {
            ApplyViewMode("cards");
            e.Handled = true;
        }
        else if (ctrl && (e.Key == Key.D2 || e.Key == Key.NumPad2))
        {
            ApplyViewMode("list");
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            if (SearchBox.Text.Length > 0) SearchBox.Text = "";
            else if (_store.Data.CloseToTray) HideToTray();
            e.Handled = true;
        }
        else if (!SearchBox.IsKeyboardFocused && !RunBox.IsKeyboardFocused &&
                 RunPanel.Visibility != Visibility.Visible &&
                 Keyboard.Modifiers == ModifierKeys.None && e.Key is >= Key.A and <= Key.Z)
        {
            // Börja skriva var som helst i fönstret så hamnar texten i sökrutan.
            SearchBox.Focus();
        }
    }

    // ─────────────────────────── Starta ───────────────────────────

    private void Run(WinCommand cmd, bool forceAdmin = false)
    {
        if (cmd.ConfirmText is { } question)
        {
            ShowFromTray(); // frågan behöver ett synligt fönster när kommandot startas från systemfältet
            if (MessageBox.Show(this, question, $"WinKey – {cmd.Name}",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) != MessageBoxResult.Yes)
            {
                SetStatus($"{cmd.Name}: avbrutet.");
                return;
            }
        }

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
            ShowFromTray();
            MessageBox.Show(this,
                $"Det gick inte att starta ”{cmd.Name}”.\n\n{ex.Message}\n\n" +
                "Vissa verktyg (t.ex. gpedit.msc, secpol.msc, lusrmgr.msc och Hyper-V) finns bara i Windows Pro, Enterprise och Education eller måste aktiveras först.",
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

    // ─────────────────────────── Kör kommando ───────────────────────────

    private void RunBox_TextChanged(object sender, TextChangedEventArgs e)
        => RunHint.Visibility = RunBox.Text.Length == 0 ? Visibility.Visible : Visibility.Collapsed;

    private void RunBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            ExecuteRunBox(forceAdmin: Keyboard.Modifiers.HasFlag(ModifierKeys.Control));
            e.Handled = true;
        }
        else if (e.Key == Key.Down && _history.Count > 0)
        {
            // Pil ned bläddrar i historiken.
            int i = _history.IndexOf(RunBox.Text.Trim());
            RunBox.Text = _history[Math.Min(i + 1, _history.Count - 1)];
            RunBox.CaretIndex = RunBox.Text.Length;
            e.Handled = true;
        }
        else if (e.Key == Key.Up && _history.Count > 0)
        {
            int i = _history.IndexOf(RunBox.Text.Trim());
            if (i > 0) RunBox.Text = _history[i - 1];
            RunBox.CaretIndex = RunBox.Text.Length;
            e.Handled = true;
        }
    }

    private void RunButton_Click(object sender, RoutedEventArgs e) => ExecuteRunBox(forceAdmin: false);

    private void ExecuteRunBox(bool forceAdmin)
    {
        string line = RunBox.Text.Trim();
        if (line.Length == 0) { RunBox.Focus(); return; }

        bool admin = forceAdmin || RunAsAdmin.IsChecked == true;
        try
        {
            if (CommandRunner.RunLine(line, RunInConsole.IsChecked == true, admin))
            {
                _store.AddRunHistory(line);
                _history.Clear();
                foreach (var h in _store.Data.RunHistory) _history.Add(h);
                UpdateHistoryEmpty();
                SetStatus($"Körde: {line}");
                RunBox.SelectAll();
            }
            else
            {
                SetStatus("Avbrutet – administratörsbehörighet gavs inte.");
            }
        }
        catch (Exception ex)
        {
            SetStatus("Kunde inte köra kommandot.");
            MessageBox.Show(this,
                $"Windows hittar inte ”{line}”.\n\n{ex.Message}\n\n" +
                "Tips: kommandon som ipconfig, ping och netstat körs i kommandotolken – kryssa i ”Visa resultatet i kommandofönster”.",
                "WinKey", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        RunBox.Focus();
    }

    private void UpdateHistoryEmpty()
        => HistoryEmpty.Visibility = _history.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

    private void HistoryList_Click(object sender, MouseButtonEventArgs e)
    {
        if ((e.OriginalSource as FrameworkElement)?.DataContext is string line)
        {
            RunBox.Text = line;
            RunBox.CaretIndex = line.Length;
            RunBox.Focus();
        }
    }

    private void HistoryList_DoubleClick(object sender, MouseButtonEventArgs e)
    {
        if ((e.OriginalSource as FrameworkElement)?.DataContext is string line)
        {
            RunBox.Text = line;
            ExecuteRunBox(forceAdmin: false);
        }
    }

    private void ClearHistory_Click(object sender, RoutedEventArgs e)
    {
        _store.Data.RunHistory.Clear();
        _store.Save();
        _history.Clear();
        UpdateHistoryEmpty();
        SetStatus("Historiken rensades.");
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

    // ─────────────────────────── Inställningar ───────────────────────────

    private void LoadOptions()
    {
        _loadingOptions = true;
        OptHotkey.IsChecked = _store.Data.HotkeyEnabled;
        OptCloseToTray.IsChecked = _store.Data.CloseToTray;
        OptAutoUpdate.IsChecked = _store.Data.AutoUpdateCheck;
        try { OptStartup.IsChecked = StartupManager.IsEnabled; } catch { OptStartup.IsChecked = false; }
        _loadingOptions = false;
    }

    private void Options_Changed(object sender, RoutedEventArgs e)
    {
        if (_loadingOptions) return;

        _store.Data.HotkeyEnabled = OptHotkey.IsChecked == true;
        _store.Data.CloseToTray = OptCloseToTray.IsChecked == true;
        _store.Data.AutoUpdateCheck = OptAutoUpdate.IsChecked == true;
        _store.Save();
        RegisterHotkey();

        try
        {
            if ((OptStartup.IsChecked == true) != StartupManager.IsEnabled)
                StartupManager.SetEnabled(OptStartup.IsChecked == true);
        }
        catch (Exception ex)
        {
            SetStatus("Kunde inte ändra autostart: " + ex.Message);
            LoadOptions();
            return;
        }
        SetStatus("Inställningarna sparades.");
    }

    // ─────────────────────────── Uppdateringar ───────────────────────────

    private async Task AutoCheckForUpdatesAsync()
    {
        if (!_store.Data.AutoUpdateCheck) return;
        if (_store.Data.LastUpdateCheck is DateTime last && DateTime.UtcNow - last < TimeSpan.FromHours(20)) return;
        await CheckForUpdatesAsync(manual: false);
    }

    private async Task CheckForUpdatesAsync(bool manual)
    {
        if (_updating) return;
        CheckUpdateButton.IsEnabled = false;
        if (manual) UpdateStatus.Text = "Söker efter uppdateringar …";
        try
        {
            var info = await UpdateService.GetLatestAsync();
            _store.Data.LastUpdateCheck = DateTime.UtcNow;
            _store.Save();

            if (UpdateService.IsNewer(info.Version, AppInfo.Version))
            {
                ShowAvailableUpdate(info, notify: !manual);
            }
            else
            {
                _availableUpdate = null;
                InstallUpdateButton.Visibility = Visibility.Collapsed;
                UpdateNotesBox.Visibility = Visibility.Collapsed;
                UpdateBanner.Visibility = Visibility.Collapsed;
                UpdateStatus.Text = $"Du har den senaste versionen (kontrollerat {DateTime.Now:yyyy-MM-dd HH:mm}).";
            }
        }
        catch (Exception ex)
        {
            // Automatisk sökning utan nät ska inte störa – bara den manuella visar felet.
            if (manual) UpdateStatus.Text = "Kunde inte söka efter uppdateringar: " + ex.Message;
        }
        finally
        {
            CheckUpdateButton.IsEnabled = !_updating;
        }
    }

    private void ShowAvailableUpdate(UpdateInfo info, bool notify)
    {
        _availableUpdate = info;
        UpdateStatus.Text = string.IsNullOrWhiteSpace(info.Date)
            ? $"Version {info.Version} finns att hämta."
            : $"Version {info.Version} finns att hämta (publicerad {info.Date}).";
        UpdateNotesTitle.Text = $"Nytt i version {info.Version}";
        UpdateNotes.Text = string.IsNullOrWhiteSpace(info.Notes) ? "Se rolfit.se/program/winkey/." : info.Notes;
        UpdateNotesBox.Visibility = Visibility.Visible;
        InstallUpdateButton.Visibility = Visibility.Visible;
        UpdateBannerText.Text = $"Ny version {info.Version} – visa";
        UpdateBanner.Visibility = Visibility.Visible;

        if (notify && !IsVisible)
            _tray.ShowBalloon($"WinKey {info.Version} finns", "Öppna WinKey → Inställningar & om för att uppdatera.");
    }

    private async void CheckUpdate_Click(object sender, RoutedEventArgs e) => await CheckForUpdatesAsync(manual: true);

    private void UpdateBanner_Click(object sender, RoutedEventArgs e) => SelectNav(NavEntry.AboutKey);

    private void OpenUpdatePage_Click(object sender, RoutedEventArgs e)
    {
        try { Process.Start(new ProcessStartInfo(UpdateService.PageUrl) { UseShellExecute = true }); }
        catch (Exception ex) { SetStatus("Kunde inte öppna webbläsaren: " + ex.Message); }
    }

    private async void InstallUpdate_Click(object sender, RoutedEventArgs e)
    {
        if (_availableUpdate is not { } info || _updating) return;

        _updating = true;
        InstallUpdateButton.IsEnabled = false;
        CheckUpdateButton.IsEnabled = false;
        try
        {
            var progress = new Progress<int>(p => UpdateStatus.Text = $"Laddar ner version {info.Version} … {p} %");
            UpdateStatus.Text = $"Laddar ner version {info.Version} …";
            string installer = await UpdateService.DownloadAsync(info, progress);

            UpdateStatus.Text = "Startar installationen – WinKey stängs och installationen tar över.";
            Process.Start(new ProcessStartInfo(installer) { UseShellExecute = true });
            ExitApp();
        }
        catch (Exception ex)
        {
            UpdateStatus.Text = "Uppdateringen misslyckades: " + ex.Message;
            _updating = false;
            InstallUpdateButton.IsEnabled = true;
            CheckUpdateButton.IsEnabled = true;
        }
    }

    // ─────────────────────────── Snabbtangent och systemfält ───────────────────────────

    private void RegisterHotkey()
    {
        var hwnd = new WindowInteropHelper(this).Handle;
        if (hwnd == IntPtr.Zero) return;

        if (_store.Data.HotkeyEnabled)
        {
            bool ok = _hotkey.Register(hwnd);
            HotkeyWarning.Visibility = ok ? Visibility.Collapsed : Visibility.Visible;
        }
        else
        {
            _hotkey.Unregister();
            HotkeyWarning.Visibility = Visibility.Collapsed;
        }
    }

    private void ToggleFromHotkey()
    {
        if (IsVisible && IsActive && WindowState != WindowState.Minimized)
            HideToTray();
        else
            ShowFromTray();
    }

    /// <summary>Visar fönstret och lägger det överst, med fokus i sökrutan.</summary>
    public void ShowFromTray()
    {
        Show();
        if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        Activate();
        // Knep för att få fönstret överst även när ett annat program har fokus.
        Topmost = true;
        Topmost = false;
        Focus();

        if (CurrentNav?.Key == BatteryKey && SearchBox.Text.Length == 0)
            BatteryPanel.Start();

        if (CurrentNav?.Key == RunKey)
        {
            RunBox.Focus();
            RunBox.SelectAll();
        }
        else
        {
            SearchBox.Focus();
            SearchBox.SelectAll();
        }
    }

    private void HideToTray()
    {
        BatteryPanel.Stop(); // ingen mätning när ingen tittar
        Hide();
        if (!_store.Data.TrayHintShown)
        {
            _store.Data.TrayHintShown = true;
            _store.Save();
            _tray.ShowBalloon("WinKey ligger kvar här",
                $"Tryck {HotkeyService.Display} eller klicka på ikonen för att ta fram WinKey igen. Högerklicka för favoriter och Avsluta.");
        }
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (!_exiting && _store.Data.CloseToTray)
        {
            e.Cancel = true;
            HideToTray();
            return;
        }
        base.OnClosing(e);
    }

    protected override void OnClosed(EventArgs e)
    {
        _hotkey.Dispose();
        _tray.Dispose();
        base.OnClosed(e);
        Application.Current.Shutdown();
    }

    private void ExitApp_Click(object sender, RoutedEventArgs e) => ExitApp();

    public void ExitApp()
    {
        _exiting = true;
        Close();
    }

    // ─────────────────────────── Mörk titelrad ───────────────────────────

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);

    private void UseDarkTitleBar()
    {
        global::WinKey.Services.ThemedTitleBar.Anvand(this);
    }
}
