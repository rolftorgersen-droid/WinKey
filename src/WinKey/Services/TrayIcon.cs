using WinKey.Models;
using Forms = System.Windows.Forms;

namespace WinKey.Services;

/// <summary>Ikonen i systemfältet med snabbmeny för favoriter och senast använda.</summary>
public sealed class TrayIcon : IDisposable
{
    private readonly Forms.NotifyIcon _icon;
    private readonly Forms.ToolStripMenuItem _favorites = new("Favoriter");
    private readonly Forms.ToolStripMenuItem _recent = new("Senast använda");
    private readonly Func<IEnumerable<WinCommand>> _getFavorites;
    private readonly Func<IEnumerable<WinCommand>> _getRecent;
    private readonly Action<WinCommand> _run;

    public event Action? ShowRequested;
    public event Action? ExitRequested;

    public TrayIcon(Func<IEnumerable<WinCommand>> getFavorites, Func<IEnumerable<WinCommand>> getRecent, Action<WinCommand> run)
    {
        _getFavorites = getFavorites;
        _getRecent = getRecent;
        _run = run;

        var menu = new Forms.ContextMenuStrip();
        var show = new Forms.ToolStripMenuItem($"Visa WinKey   ({HotkeyService.Display})");
        show.Font = new System.Drawing.Font(show.Font, System.Drawing.FontStyle.Bold);
        show.Click += (_, _) => ShowRequested?.Invoke();
        var exit = new Forms.ToolStripMenuItem("Avsluta WinKey");
        exit.Click += (_, _) => ExitRequested?.Invoke();

        menu.Items.Add(show);
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add(_favorites);
        menu.Items.Add(_recent);
        menu.Items.Add(new Forms.ToolStripSeparator());
        menu.Items.Add(exit);
        menu.Opening += (_, _) => RebuildSubmenus();

        _icon = new Forms.NotifyIcon
        {
            Icon = LoadIcon(),
            Text = "WinKey",
            ContextMenuStrip = menu,
            Visible = true
        };
        _icon.MouseClick += (_, e) =>
        {
            if (e.Button == Forms.MouseButtons.Left) ShowRequested?.Invoke();
        };
    }

    private void RebuildSubmenus()
    {
        Fill(_favorites, _getFavorites(), "Inga favoriter ännu");
        Fill(_recent, _getRecent(), "Inget startat ännu");
    }

    private void Fill(Forms.ToolStripMenuItem parent, IEnumerable<WinCommand> commands, string emptyText)
    {
        parent.DropDownItems.Clear();
        foreach (var cmd in commands.Take(20))
        {
            var item = new Forms.ToolStripMenuItem(cmd.RequiresAdmin ? $"{cmd.Name}  (admin)" : cmd.Name);
            var c = cmd;
            item.Click += (_, _) => _run(c);
            parent.DropDownItems.Add(item);
        }
        if (parent.DropDownItems.Count == 0)
            parent.DropDownItems.Add(new Forms.ToolStripMenuItem(emptyText) { Enabled = false });
    }

    public void ShowBalloon(string title, string text)
    {
        _icon.BalloonTipTitle = title;
        _icon.BalloonTipText = text;
        _icon.ShowBalloonTip(4000);
    }

    private static System.Drawing.Icon LoadIcon()
    {
        var info = System.Windows.Application.GetResourceStream(new Uri("pack://application:,,,/Assets/WinKey.ico"));
        if (info is null) return System.Drawing.SystemIcons.Application;
        using var stream = info.Stream;
        return new System.Drawing.Icon(stream, Forms.SystemInformation.SmallIconSize);
    }

    public void Dispose()
    {
        _icon.Visible = false;
        _icon.Dispose();
    }
}
