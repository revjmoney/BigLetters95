using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

public class Banner : Form {
    static readonly string[] Texts = { "Thank you for your capital letter.", "We have noticed a pattern.", "Our attorneys have been notified.", "Please. We have families." };
    readonly Label l = new Label(); readonly Timer fade = new Timer();
    int hold; DateTime changed = DateTime.MinValue;
    protected override bool ShowWithoutActivation { get { return true; } }
    // no-activate, layered, click-through, tool window
    protected override CreateParams CreateParams { get { CreateParams c = base.CreateParams; c.ExStyle |= 0x080800A0; return c; } }
    public Banner(bool offscreen) {
        FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; TopMost = true; StartPosition = FormStartPosition.Manual; Opacity = 0;
        Rectangle s = Screen.PrimaryScreen.Bounds;
        Bounds = offscreen ? new Rectangle(-9000, -9000, 400, 80) : new Rectangle(s.X, s.Y, s.Width, 80);
        l.Dock = DockStyle.Fill; l.TextAlign = ContentAlignment.MiddleCenter; l.Font = new Font("Impact", 26); Controls.Add(l);
        fade.Interval = 50;
        fade.Tick += delegate {
            if (hold > 0) { hold--; Opacity = Math.Min(0.85, Opacity + 0.1); }
            else { Opacity = Math.Max(0, Opacity - 0.08); if (Opacity <= 0) fade.Stop(); }
        };
    }
    public void Notify(int level) {
        hold = 22;   // stays up while typing rather than blinking per letter
        if ((DateTime.Now - changed).TotalMilliseconds >= 500) {
            changed = DateTime.Now;
            l.Text = Texts[level];
            BackColor = level == 0 ? Color.SteelBlue : level == 1 ? Color.Gold : Color.Firebrick;
            l.ForeColor = level == 1 ? Color.Black : Color.White;
        }
        if (!fade.Enabled) fade.Start();
    }
    protected override void Dispose(bool d) { if (d) fade.Dispose(); base.Dispose(d); }
}

public class MarketWindow : BaseWindow {
    readonly Label[] cells = new Label[26]; readonly Label left;
    readonly Banner banner; bool closing;
    public MarketWindow(Flow f) : base(f, "Letter Market (OPEN)", 420, 215) {
        F.EnsureVisit();
        TopMost = true;
        Lbl("Caps Lock is on. Type anywhere. Press Caps Lock to stop.", 15, 10, 390, 18);
        for (int i = 0; i < 26; i++) { cells[i] = Lbl("", 15 + (i % 6) * 66, 32 + (i / 6) * 24, 64, 20); cells[i].Font = new Font("Courier New", 8.25f); }
        left = Lbl("", 15, 160, 390, 40); left.Font = new Font("Courier New", 12, FontStyle.Bold);
        banner = new Banner(F.Offscreen);
        Every(500, Draw);
    }
    protected override void OnShown(EventArgs e) {
        base.OnShown(e);
        if (!F.Listen(OnKey)) { Stop(Outcome.CapsOff, "The market is closed today. Computers."); return; }
        F.Native.SetCaps(true);
        banner.Show();
        Draw();
        Say("Budget is " + Rules.Cu(F.Visit.Budget) + ". Don't spend it all in one word.");
    }
    void Draw() {
        for (int i = 0; i < 26; i++) {
            char c = (char)('A' + i);
            cells[i].Text = c + " " + Rules.Cu(F.Visit.Market.Price(c));
            cells[i].ForeColor = F.Visit.Market.Crashed ? Color.Maroon : F.Visit.Declared[i] ? Color.Black : Color.Gray;
        }
        left.Text = Rules.Cu(F.Visit.Left) + " CU left" + (F.Visit.Market.Crashed ? "   MARKET CRASH" : "");
    }
    void OnKey(Key95 k) {
        if (closing) return;
        if (k.Vk == 0x14) { Stop(Outcome.CapsOff, "I'll put you down as restrained."); return; }
        if (k.Modified) return;
        F.Visit.Type((char)k.Vk);
        Draw();
        banner.Notify(Rules.BannerLevel(F.Visit.Left, F.Visit.Budget));
        if (F.Visit.Broke) Stop(Outcome.Zero, "And that's the toner.");
        else if (F.Visit.LastCrashed) Say("Five vowels. You crashed it. That was my pension.");
        else if (F.Visit.LastCited) Say("That's not on your form, hon.");
    }
    void Stop(Outcome o, string line) {
        closing = true; F.Outcome = o;
        F.Native.StopHook();
        Text = "Letter Market (CLOSED)";
        Say(line);
        // Wait until a real Caps Lock press has landed before reading its state.
        After(F.Fast ? 4000 : 200, delegate { F.Native.SetCaps(F.InitialCaps); });
        After(F.Fast ? 6000 : 2500, delegate { F.Next(); });
    }
    protected override void Dispose(bool d) { if (d) banner.Dispose(); base.Dispose(d); }
}

public class AppealWindow : BaseWindow {
    public readonly TextBox Plea = new TextBox(); public readonly Button File, Waive; readonly Label ruling;
    bool open, done;
    public AppealWindow(Flow f) : base(f, "Court of Capital Appeals", 420, 220) {
        Lbl("State your case (10 characters minimum):", 15, 10, 390, 18);
        Plea.Multiline = true; Plea.SetBounds(15, 30, 390, 80); Controls.Add(Plea);
        ruling = Lbl("", 15, 118, 390, 48); ruling.Font = new Font("Courier New", 10, FontStyle.Bold);
        File = Btn("Throw self on mercy", 15, 172, 190, delegate { Grant(); }); File.Enabled = false;
        Waive = Btn("Accept my fate", 215, 172, 190, delegate { Adjourn(AppealResult.Waived, "Case dismissed."); });
        Every(100, delegate { File.Enabled = !open && !done && Plea.Text.Trim().Length >= 10; });
    }
    protected override void OnShown(EventArgs e) { base.OnShown(e); Say("All rise. I'm also the bailiff."); }
    void Grant() {
        open = true; File.Enabled = false; Waive.Enabled = false; Plea.Enabled = false;
        if (!F.Listen(OnKey)) { Adjourn(AppealResult.Expired, "The court's keyboard is broken."); return; }
        ruling.Text = "GRANTED. The court awards one (1) letter. It is X. You have 30 seconds.";
        Say("The court grants you one letter. It is X.");
        F.Native.SetCaps(true);
        After(30000, delegate { Adjourn(AppealResult.Expired, "Time. Court is adjourned."); });
    }
    void OnKey(Key95 k) {
        if (done) return;
        if (k.Vk == 0x14) Adjourn(AppealResult.Waived, "The defendant has left the building.");
        else if (k.Modified) return;
        else if (k.Vk == 'X') Adjourn(AppealResult.Granted, "Beautiful. Was it worth it.");
        else Adjourn(AppealResult.Contempt, "That was not X. Contempt.");
    }
    void Adjourn(AppealResult r, string line) {
        if (done) return;
        done = true; F.Appeal = r; Waive.Enabled = false; File.Enabled = false;
        F.Native.StopHook();
        ruling.Text = r == AppealResult.Granted ? "SO ORDERED." : "ADJOURNED.";
        Say(line);
        After(F.Fast ? 4000 : 200, delegate { F.Native.SetCaps(F.InitialCaps); });
        After(F.Fast ? 6000 : 2500, delegate { F.Next(); });
    }
}

public class AuditWindow : BaseWindow {
    public readonly Button Go; readonly TextBox paper = new TextBox();
    public AuditWindow(Flow f) : base(f, "Dot Matrix Audit", 400, 290) {
        paper.Multiline = true; paper.ReadOnly = true; paper.ScrollBars = ScrollBars.Vertical;
        paper.Font = new Font("Courier New", 9); paper.BackColor = Color.Honeydew; paper.SetBounds(15, 12, 370, 225); Controls.Add(paper);
        Go = Btn("Tear along perforation", 110, 248, 180, delegate { F.Next(); }); Go.Enabled = false;
        Visit v = F.Visit;
        StringBuilder s = new StringBuilder("o  OFFICE OF CAPITAL LETTERS\n");
        for (int i = 0; i < 26; i++) if (v.Counts[i] > 0)
            s.AppendFormat("o  {0} x {1,-4}{2}\n", (char)('A' + i), v.Counts[i], v.Declared[i] ? "" : " UNDECLARED");
        decimal fines = v.Citations * Rules.CitationFine, letters = v.Spent - fines;
        s.AppendFormat("o  Letters   {0,9} CU\no  Citations {1,9} CU\n", Rules.Cu(letters), Rules.Cu(fines));
        s.AppendFormat("o  Yelling surcharge (3%) {0} CU\no  Surcharge waived (yelled at us) -{0} CU\n", Rules.Cu(letters * 0.03m));
        s.AppendFormat("o  TOTAL     {0,9} CU\no  Debt      {1,9} CU\no  Score     {2} -> {3}\n", Rules.Cu(v.Spent), Rules.Cu(v.Debt), F.Rec.Score, F.Projected().Score);
        s.Append("o  *** KEEP FOR 7 YEARS ***");
        string[] lines = s.ToString().Split('\n'); int n = 0; Timer t = null;
        t = Every(220, delegate {
            paper.AppendText(lines[n] + "\r\n"); F.Sound.Tones(new[] { 900, 700, 900, 650 }, 30);
            if (++n == lines.Length) { t.Stop(); Go.Enabled = true; }
        });
    }
}

public class SurveyWindow : BaseWindow {
    public readonly RadioButton[] Opt = new RadioButton[5]; public readonly Button Submit;
    public SurveyWindow(Flow f) : base(f, "Exit Interview", 360, 220) {
        Lbl("How satisfied were you with your capital letters?", 15, 12, 330, 18);
        string[] t = { "Very Satisfied", "Satisfied", "Neutral", "Dissatisfied", "Very Dissatisfied" };
        Submit = Btn("Submit honest feedback", 90, 175, 180, delegate { F.Next(); }); Submit.Enabled = false;
        for (int i = 0; i < 5; i++) {
            RadioButton r = new RadioButton(); r.Text = t[i]; r.SetBounds(30, 38 + i * 24, 250, 22); r.Enabled = i == 0;
            Opt[i] = r; Controls.Add(r);
        }
        Opt[0].CheckedChanged += delegate { Submit.Enabled = Opt[0].Checked; };
    }
    protected override void OnShown(EventArgs e) { base.OnShown(e); Say("Be honest. They read these."); }
}

public class ProWindow : BaseWindow {
    public readonly Button Fax, Done; readonly Label line;
    public ProWindow(Flow f) : base(f, "BigLetters95 Pro", 380, 180) {
        Lbl("Unlock the semicolon.", 15, 12, 350, 34).Font = new Font("Impact", 18);
        Lbl("BigLetters95 Pro is available by fax only: 555-0195\r\nThere is no price. Nobody has ever gotten through.", 15, 54, 350, 34);
        line = Lbl("", 15, 96, 350, 20);
        Fax = Btn("Send fax", 15, 132, 160, delegate { line.Text = "Line busy. Please try again."; F.Sound.Tones(new[] { 480, 0, 480, 0, 480, 0 }, 300); });
        Done = Btn("Live without it", 205, 132, 160, delegate { F.Next(); });
    }
    protected override void OnShown(EventArgs e) { base.OnShown(e); Say("I have to show you this. They make me."); }
}

public class GoodbyeWindow : BaseWindow {
    public readonly Button Ok;
    public GoodbyeWindow(Flow f) : base(f, "Thank You, Come Again", 440, 120) {
        bool done = F.Receipt != null;
        Lbl(done ? F.Receipt : "Your departure has been noted.", 15, 12, 410, 48);
        if (done) Lbl(F.EndNote == "" ? "Receipt copied to your clipboard." : F.EndNote, 15, 62, 410, 18);
        Ok = Btn("Leave", 160, 84, 120, delegate { F.End(); });
    }
    protected override void OnShown(EventArgs e) { base.OnShown(e); Say(F.Receipt != null ? "Next." : "I'll put you down as undecided."); }
}
