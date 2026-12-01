using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

public class BaseWindow : Form {
    protected readonly Flow F;
    public readonly Label Doris = new Label();
    readonly List<Timer> timers = new List<Timer>();
    Timer typing;
    protected override bool ShowWithoutActivation { get { return F.Offscreen; } }

    public BaseWindow(Flow f, string title, int w, int h) {
        F = f;
        Text = title; ClientSize = new Size(w, h + 70);
        StartPosition = FormStartPosition.CenterScreen; FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; BackColor = Color.Silver; Font = new Font("Microsoft Sans Serif", 8.25f);
        Doris.SetBounds(10, h + 4, w - 20, 40); Doris.ForeColor = Color.Navy; Doris.Font = new Font(Font, FontStyle.Italic);
        Lbl("Emergency exit: Ctrl+Alt+Q", 10, h + 48, w - 20, 16).ForeColor = Color.DimGray;
        Controls.Add(Doris);
    }
    protected Label Lbl(string s, int x, int y, int w, int h) {
        Label l = new Label(); l.Text = s; l.SetBounds(x, y, w, h); l.UseMnemonic = false; Controls.Add(l); return l;
    }
    protected Button Btn(string s, int x, int y, int w, EventHandler click) {
        Button b = new Button(); b.Text = s; b.SetBounds(x, y, w, 30); b.Click += click; Controls.Add(b); return b;
    }
    // Both stop with the window, so nothing fires late.
    protected Timer Every(int ms, Action a) {
        Timer t = new Timer(); t.Interval = Math.Max(1, F.Ms(ms));
        t.Tick += delegate { if (!F.Ended && !IsDisposed) a(); };
        timers.Add(t); t.Start(); return t;
    }
    protected Timer After(int ms, Action a) {
        Timer t = null;
        t = Every(ms, delegate { t.Stop(); a(); });
        return t;
    }
    protected void Say(string s) {
        F.Sound.Say(s);
        int n = 0;
        if (typing != null) typing.Stop();
        Doris.Text = "";
        Timer mine = null;
        mine = typing = Every(30, delegate {
            n = Math.Min(s.Length, n + 1);
            Doris.Text = "Doris: " + s.Substring(0, n);
            if (n == s.Length) mine.Stop();
        });
    }
    protected override void Dispose(bool d) {
        if (d) foreach (Timer t in timers) t.Dispose();
        base.Dispose(d);
    }
}
