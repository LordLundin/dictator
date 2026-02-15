using System.Runtime.InteropServices;

namespace Dictator;

public class HotkeyManager : IDisposable
{
    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    private const uint MOD_CONTROL = 0x0002;
    private const uint MOD_ALT = 0x0001;
    private const uint MOD_NOREPEAT = 0x4000;

    private const uint VK_R = 0x52;
    private const uint VK_P = 0x50;
    private const uint VK_S = 0x53;

    public const int HOTKEY_RECORD = 1;
    public const int HOTKEY_PAUSE = 2;
    public const int HOTKEY_STOP = 3;

    public const int WM_HOTKEY = 0x0312;

    private readonly IntPtr _windowHandle;
    private bool _disposed;

    public HotkeyManager(IntPtr windowHandle)
    {
        _windowHandle = windowHandle;

        var mods = MOD_CONTROL | MOD_ALT | MOD_NOREPEAT;

        if (!RegisterHotKey(_windowHandle, HOTKEY_RECORD, mods, VK_R))
            throw new InvalidOperationException("Failed to register Ctrl+Alt+R hotkey. It may be in use by another application.");

        if (!RegisterHotKey(_windowHandle, HOTKEY_PAUSE, mods, VK_P))
            throw new InvalidOperationException("Failed to register Ctrl+Alt+P hotkey. It may be in use by another application.");

        if (!RegisterHotKey(_windowHandle, HOTKEY_STOP, mods, VK_S))
            throw new InvalidOperationException("Failed to register Ctrl+Alt+S hotkey. It may be in use by another application.");
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        UnregisterHotKey(_windowHandle, HOTKEY_RECORD);
        UnregisterHotKey(_windowHandle, HOTKEY_PAUSE);
        UnregisterHotKey(_windowHandle, HOTKEY_STOP);
    }
}
