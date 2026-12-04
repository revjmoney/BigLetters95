using System;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
[assembly: AssemblyTitle("BigLetters95")]
[assembly: AssemblyProduct("BigLetters95 Service Pack 2")]
[assembly: AssemblyVersion("4.0.950.0")]
[assembly: AssemblyFileVersion("4.0.950.0")]
[assembly: AssemblyInformationalVersion("4.00.950 SP2")]

static class Program {
    static Flow flow;
    static bool crashed;
    static void Crash() {
        if (crashed) return;
        crashed = true;
        if (flow != null) flow.Release();
        MessageBox.Show("This office is closed due to an incident.", "BigLetters95");
        Environment.Exit(1);
    }
    [STAThread]
    static void Main(string[] args) {
        Application.EnableVisualStyles(); OfficeIcon.UseForWindows();
        if (Array.IndexOf(args, "/amnesty") >= 0) {
            bool ok = Record.Amnesty(Record.DefaultPath);
            MessageBox.Show(ok ? "Amnesty granted. We have never met." : "Amnesty denied. The file is in use.", "BigLetters95");
            return;
        }
        bool mine;
        using (Mutex m = new Mutex(true, "Local\\BigLetters95", out mine)) {
            if (!mine) { MessageBox.Show("Window closed. Please use the other window.", "BigLetters95"); return; }
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate { Crash(); };
            AppDomain.CurrentDomain.UnhandledException += delegate { Crash(); };
            flow = new Flow(new RealNative(), new RealSound(), Record.DefaultPath, new Random(), delegate { return DateTime.Now; });
            flow.Fast = Array.IndexOf(args, "/fast") >= 0;
            flow.OnEnd += delegate { Application.ExitThread(); };
            if (!flow.Start()) {
                MessageBox.Show("Ctrl+Alt+Q is in use by another program, so the emergency exit is blocked. The fire marshal will not let us open.", "BigLetters95");
                return;
            }
            if (!flow.Ended) Application.Run();
            GC.KeepAlive(m);
        }
    }
}
