using System.Runtime.InteropServices;
using System.Windows.Interop;
using System.Windows.Threading;

namespace Launchpad.App.Services;

/// <summary>
/// Raises <see cref="Changed"/> when an app is installed or removed: the shell notifies us about <c>shell:AppsFolder</c>,
/// which covers classic and Store apps alike, so nothing is polled. Create on the UI thread.
/// </summary>
public sealed class AppsWatcher : IDisposable
{
    private const int Message = 0x8000 + 1;   // WM_APP + 1
    private const int Sources = 0x0001 | 0x0002 | 0x8000;   // interrupt level, shell level, new delivery
    private const int Events = 0x0001 | 0x0002 | 0x0004 | 0x1000;   // rename, create, delete, folder updated

    private readonly HwndSource _source;
    private readonly DispatcherTimer _settle = new() { Interval = TimeSpan.FromSeconds(1) };   // installers report in bursts
    private readonly uint _registration;

    public event Action? Changed;

    public AppsWatcher()
    {
        _source = new HwndSource(new HwndSourceParameters("Launchpad.AppsWatcher") { ParentWindow = new IntPtr(-3) /* HWND_MESSAGE */, Width = 0, Height = 0 });
        _source.AddHook(WndProc);
        _settle.Tick += (_, _) => { _settle.Stop(); Changed?.Invoke(); };

        if (SHParseDisplayName("shell:AppsFolder", IntPtr.Zero, out IntPtr pidl, 0, out _) != 0) return;
        var entry = new Entry { Pidl = pidl, Recursive = true };
        _registration = SHChangeNotifyRegister(_source.Handle, Sources, Events, Message, 1, ref entry);
        Marshal.FreeCoTaskMem(pidl);
        Diag.Log($"apps watcher registered={_registration != 0}");
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == Message)
        {
            handled = true;
            _settle.Stop();
            _settle.Start();
        }
        return IntPtr.Zero;
    }

    public void Dispose()
    {
        _settle.Stop();
        if (_registration != 0) SHChangeNotifyDeregister(_registration);
        _source.Dispose();
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Entry
    {
        public IntPtr Pidl;
        [MarshalAs(UnmanagedType.Bool)] public bool Recursive;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHParseDisplayName(string name, IntPtr bindContext, out IntPtr pidl, uint attributesIn, out uint attributesOut);

    [DllImport("shell32.dll")]
    private static extern uint SHChangeNotifyRegister(IntPtr hwnd, int sources, int events, int message, int count, ref Entry entry);

    [DllImport("shell32.dll")]
    private static extern bool SHChangeNotifyDeregister(uint id);
}
