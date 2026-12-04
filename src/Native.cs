using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

public struct Key95 { public int Vk; public bool Injected, Modified; }

public interface INative {
    bool CapsOn { get; }
    void SetCaps(bool on);
    bool RegisterPanic(IntPtr hwnd);
    void UnregisterPanic(IntPtr hwnd);
    bool OfficeHolds();        // another Office of Useless Software program holds Ctrl+Alt+Q
    void HoldOffice();
    void BroadcastLeave();     // tells every Office program to leave
    int LeaveMessage { get; }
    bool StartHook(Action<Key95> onKey);
    void StopHook();
    bool Copy(string text);
}

public class RealNative : INative {
    public const int WM_HOTKEY = 0x312, HotkeyId = 95;
    delegate IntPtr HookProc(int code, IntPtr w, IntPtr l);
    [DllImport("user32.dll")] static extern short GetKeyState(int vk);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int vk);
    [DllImport("user32.dll")] static extern void keybd_event(byte vk, byte scan, uint flags, UIntPtr extra);
    [DllImport("user32.dll", SetLastError = true)] static extern IntPtr SetWindowsHookEx(int id, HookProc p, IntPtr mod, uint thread);
    [DllImport("user32.dll")] static extern bool UnhookWindowsHookEx(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr CallNextHookEx(IntPtr h, int code, IntPtr w, IntPtr l);
    [DllImport("user32.dll")] static extern bool RegisterHotKey(IntPtr h, int id, uint mods, uint vk);
    [DllImport("user32.dll")] static extern bool UnregisterHotKey(IntPtr h, int id);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern IntPtr GetModuleHandle(string name);

    readonly HookProc proc;   // kept in a field so it is not collected while hooked
    IntPtr hook = IntPtr.Zero;
    Action<Key95> sink;
    public RealNative() { proc = Callback; }

    // A thread's key state can lag while another app has focus. A new thread starts with a current copy.
    public bool CapsOn {
        get {
            bool on = false;
            Thread t = new Thread(delegate() { on = (GetKeyState(0x14) & 1) != 0; });
            t.Start(); t.Join();
            return on;
        }
    }
    public void SetCaps(bool on) {
        if (CapsOn == on) return;
        keybd_event(0x14, 0x3A, 0, UIntPtr.Zero);
        keybd_event(0x14, 0x3A, 2, UIntPtr.Zero);
    }
    public bool RegisterPanic(IntPtr hwnd) { return RegisterHotKey(hwnd, HotkeyId, 0x4003, 0x51); }   // Ctrl+Alt+Q, no repeat
    public void UnregisterPanic(IntPtr hwnd) { UnregisterHotKey(hwnd, HotkeyId); }

    // Ctrl+Alt+Q is shared by the Office of Useless Software: the first program holds the key and this mutex,
    // later ones listen, and the holder's broadcast makes them all leave.
    public const string OfficeMutex = @"Local\OfficeOfUselessSoftware.QuitKey", OfficeLeave = "OfficeOfUselessSoftware.Leave";
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int RegisterWindowMessage(string s);
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, int m, IntPtr w, IntPtr l);
    Mutex office; int leave;
    public bool OfficeHolds() { Mutex m; if (Mutex.TryOpenExisting(OfficeMutex, out m)) { m.Dispose(); return true; } return false; }
    public void HoldOffice() { if (office == null) office = new Mutex(false, OfficeMutex); }
    public void BroadcastLeave() { PostMessage((IntPtr)0xFFFF, LeaveMessage, IntPtr.Zero, IntPtr.Zero); }
    public int LeaveMessage { get { if (leave == 0) leave = RegisterWindowMessage(OfficeLeave); return leave; } }

    public bool StartHook(Action<Key95> onKey) {
        StopHook();
        sink = onKey;
        hook = SetWindowsHookEx(13, proc, GetModuleHandle(null), 0);
        return hook != IntPtr.Zero;
    }
    public void StopHook() {
        if (hook != IntPtr.Zero) { UnhookWindowsHookEx(hook); hook = IntPtr.Zero; }
        sink = null;
    }
    static bool Down(int vk) { return (GetAsyncKeyState(vk) & 0x8000) != 0; }

    // Observes only: every key is always passed on.
    IntPtr Callback(int code, IntPtr w, IntPtr l) {
        Action<Key95> s = sink;
        if (code >= 0 && s != null && ((int)w == 0x100 || (int)w == 0x104)) {
            int vk = Marshal.ReadInt32(l);
            if (vk == 0x14 || (vk >= 65 && vk <= 90)) {
                Key95 k = new Key95();
                k.Vk = vk;
                k.Injected = (Marshal.ReadInt32(l, 8) & 0x10) != 0;
                k.Modified = Down(0x10) || Down(0x11) || Down(0x12) || Down(0x5B) || Down(0x5C);
                try { s(k); } catch (Exception) { }
            }
        }
        return CallNextHookEx(hook, code, w, l);
    }
    public bool Copy(string text) {
        try { Clipboard.SetDataObject(text, true, 3, 50); return true; } catch (ExternalException) { return false; }
    }
}
