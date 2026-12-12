using System.Windows;
using System.Windows.Threading;
using WinKey.Services;

namespace WinKey;

public partial class App : Application
{
    private const string MutexName = "RolfIT.WinKey.SingleInstance";
    private const string ShowEventName = "RolfIT.WinKey.Show";

    private Mutex? _mutex;
    private EventWaitHandle? _showEvent;
    private RegisteredWaitHandle? _showWait;

    protected override void OnStartup(StartupEventArgs e)
    {
        DispatcherUnhandledException += OnUnhandled;
        base.OnStartup(e);

        // Titelraden i temats färger (alla fönster).
        global::WinKey.Services.ThemedTitleBar.AnvandForAllaFonster("Sidebar", "Text", "Accent", morkt: true);

        // Bara en WinKey åt gången – startas den igen tas det befintliga fönstret fram.
        _mutex = new Mutex(true, MutexName, out bool firstInstance);
        _showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ShowEventName);
        if (!firstInstance)
        {
            _showEvent.Set();
            Shutdown();
            return;
        }

        System.Windows.Forms.Application.EnableVisualStyles(); // snyggare meny i systemfältet

        bool startHidden = e.Args.Any(a => a.Equals(StartupManager.TrayArg, StringComparison.OrdinalIgnoreCase));

        var window = new MainWindow(startHidden);
        MainWindow = window;
        if (!startHidden) window.Show();

        _showWait = ThreadPool.RegisterWaitForSingleObject(_showEvent,
            (_, _) => Dispatcher.InvokeAsync(window.ShowFromTray), null, Timeout.Infinite, executeOnlyOnce: false);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _showWait?.Unregister(null);
        _showEvent?.Dispose();
        try { _mutex?.ReleaseMutex(); } catch { /* inte ägd */ }
        _mutex?.Dispose();
        base.OnExit(e);
    }

    private void OnUnhandled(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show($"Ett oväntat fel inträffade:\n\n{e.Exception.Message}", "WinKey",
            MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}
