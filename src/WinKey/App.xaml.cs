using System.Windows;
using System.Windows.Threading;

namespace WinKey;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        DispatcherUnhandledException += OnUnhandled;
        base.OnStartup(e);
    }

    private void OnUnhandled(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show($"Ett oväntat fel inträffade:\n\n{e.Exception.Message}", "WinKey",
            MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}
