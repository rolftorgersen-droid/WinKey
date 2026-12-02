using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace WinKey.Services;

/// <summary>Global snabbtangent (Win+Shift+K) via RegisterHotKey.</summary>
public sealed class HotkeyService : IDisposable
{
    private const int WM_HOTKEY = 0x0312;
    private const int HotkeyId = 0x574B; // "WK"

    private const uint MOD_SHIFT = 0x0004;
    private const uint MOD_WIN = 0x0008;
    private const uint MOD_NOREPEAT = 0x4000;
    private const uint VK_K = 0x4B;

    public const string Display = "Win+Shift+K";

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    private HwndSource? _source;
    private bool _registered;

    public event Action? Pressed;

    public bool IsRegistered => _registered;

    /// <summary>Registrerar snabbtangenten på fönstrets handtag. Returnerar false om något annat program redan använder den.</summary>
    public bool Register(IntPtr hwnd)
    {
        Unregister();
        _source ??= HwndSource.FromHwnd(hwnd);
        _source?.AddHook(WndProc);
        _registered = RegisterHotKey(hwnd, HotkeyId, MOD_WIN | MOD_SHIFT | MOD_NOREPEAT, VK_K);
        return _registered;
    }

    public void Unregister()
    {
        if (_source is null) return;
        if (_registered) UnregisterHotKey(_source.Handle, HotkeyId);
        _registered = false;
        _source.RemoveHook(WndProc);
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WM_HOTKEY && wParam.ToInt32() == HotkeyId)
        {
            Pressed?.Invoke();
            handled = true;
        }
        return IntPtr.Zero;
    }

    public void Dispose() => Unregister();
}
