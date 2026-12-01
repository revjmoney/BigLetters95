using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

public class AmnestyWindow : BaseWindow {
    public const string Slip = "[AMNESTY RECEIPT] Caps Lock was already on. No charges filed. Served by: Doris.";
    public readonly Button Ok;
    public AmnestyWindow(Flow f) : base(f, "Amnesty Desk", 380, 90) {
        Lbl("Caps Lock was found already on. It has been turned off.\r\nNo questions will be asked.", 15, 15, 350, 35);
        Ok = Btn("Leave quietly", 125, 55, 130, delegate { F.End(); });
    }
    protected override void OnShown(EventArgs e) {
        base.OnShown(e);
        F.Native.SetCaps(false);
        Say(F.Native.Copy(Slip) ? "You're already loud." : "You're already loud. And the copier is down.");
    }
}

public class ReceptionWindow : BaseWindow {
    public readonly TextBox Eula = new TextBox(), Answer = new TextBox();
    public readonly Button Accept; public readonly int Sum;
    bool read;
    static readonly string[] Terms = {
        "ENTERPRISE CAPITALIZATION LICENSE AGREEMENT (ECLA v95.4, SP2)", "",
        "1. ACKNOWLEDGMENT OF YELLING",
        "By enabling Caps Lock, User (\"The Shouter\") acknowledges that capital letters are perceived as digital hostility, passive aggression, or boomer energy.", "",
        "2. ALLOCATION",
        "Capital letters are purchased at market price. Prices may rise while you are looking at them.", "",
        "3. EMOTIONAL LIABILITY",
        "This office, ioquake3, and your local IT department assume zero responsibility if you accidentally send an all-caps email to your boss or spouse.", "",
        "4. WHAT WE ACTUALLY DO",
        "While the Letter Market and Appeals Court are open, key presses are watched to count letters A to Z. Counts stay in memory. What you type, sign or plead is never saved or sent. Your visit count, score, debt, defaults, citations and last rejection number are kept on this PC. A receipt replaces your clipboard at the end.", "",
        "5. EXITS",
        "Ctrl+Alt+Q leaves at once, without penalty. So does losing interest, but that goes on your record.", "",
        "6. ARBITRATION",
        "Any disputes arising from accidental yelling shall be settled via a 1v1 match on Q3DM17 (The Longest Yard) with railguns only.", "",
        "7. SERVICE PACK 2",
        "Fixes issues introduced in Service Pack 1.", "",
        "[END OF CONTRACT - YOU MAY NOW SOLVE THE CAPTCHA]" };
    public ReceptionWindow(Flow f) : base(f, "BigLetters95 Reception", 440, 300) {
        Lbl("MANDATORY BIG LETTER WAIVER (scroll to bottom to unlock)", 15, 10, 410, 18);
        Eula.Multiline = true; Eula.ReadOnly = true; Eula.ScrollBars = ScrollBars.Vertical;
        Eula.SetBounds(15, 32, 410, 180); Eula.Text = string.Join("\r\n", Terms); Controls.Add(Eula);
        int a = F.Rnd.Next(11, 25), b = F.Rnd.Next(3, 9); Sum = a + b;
        Lbl("Human verification: what is " + a + " + " + b + " ?", 15, 225, 220, 20);
        Answer.SetBounds(240, 222, 80, 22); Controls.Add(Answer);
        Accept = Btn("I Accept Liability", 15, 258, 200, delegate { F.Next(); }); Accept.Enabled = false;
        Btn("Remain Humble", 225, 258, 200, delegate { Close(); });
        Every(100, delegate {   // polled because dragging a scrollbar raises no useful event
            if (Eula.GetPositionFromCharIndex(Eula.TextLength - 1).Y < Eula.ClientSize.Height) read = true;
            Accept.Enabled = read && Answer.Text.Trim() == Sum.ToString();
        });
    }
    protected override void OnShown(EventArgs e) {
        base.OnShown(e); Answer.Focus();
        Say(F.Rec.Lost ? "We lost your file." : F.Rec.Visits == 0 ? "Number. Do you have a number. You need a number."
            : F.Rec.Defaults > 0 ? "Oh. You. I remember what happened last time." : "Oh. You.");
    }
}

public class NumberWindow : BaseWindow {
    public int Serving = 12; readonly Label now; bool lunch; readonly Timer tick;
    public NumberWindow(Flow f) : base(f, "Please Take a Number", 340, 130) {
        Lbl("YOUR NUMBER", 20, 15, 140, 18); Lbl("NOW SERVING", 190, 15, 140, 18);
        Font big = new Font("Courier New", 34, FontStyle.Bold);
        Lbl("847", 15, 38, 150, 60).Font = big;
        now = Lbl("12", 185, 38, 150, 60); now.Font = big; now.ForeColor = Color.Maroon;
        tick = Every(500, Step);
        After(12000, delegate { Say("Your capital letter is important to us."); After(4000, delegate { if (!lunch) F.Sound.Music(); }); });
    }
    protected override void OnShown(EventArgs e) { base.OnShown(e); F.Sound.Music(); }
    void Step() {
        Serving = Math.Min(846, Serving + F.Rnd.Next(0, 25));
        now.Text = Serving.ToString();
        if (Serving < 846) return;
        tick.Stop(); lunch = true;
        now.Font = new Font("Courier New", 14, FontStyle.Bold); now.Text = "CLOSED\r\nFOR LUNCH";
        Say("It's my lunch. I get a lunch.");
        After(10000, delegate {
            Serving = 847; now.Text = "847"; F.Sound.Stop();
            After(1200, delegate { F.Next(); });
        });
    }
}

public class Form27BWindow : BaseWindow {
    public readonly CheckBox[] Boxes = new CheckBox[26];
    public readonly TextBox Reason = new TextBox(); public readonly Button Submit;
    bool graded;
    public Form27BWindow(Flow f) : base(f, "Form 27-B/CAPS", 440, 290) {
        Lbl("Declare every letter you intend to capitalize:", 15, 10, 400, 18);
        for (int i = 0; i < 26; i++) {
            CheckBox c = new CheckBox(); c.Text = ((char)('A' + i)).ToString();
            c.SetBounds(15 + (i % 9) * 46, 32 + (i / 9) * 26, 42, 24);
            Boxes[i] = c; Controls.Add(c);
        }
        Lbl("State your reason (20 characters minimum, this will be graded):", 15, 120, 400, 18);
        Reason.Multiline = true; Reason.SetBounds(15, 140, 410, 80); Controls.Add(Reason);
        Submit = Btn("Submit in triplicate", 130, 240, 180, delegate { Grade(); });
        Submit.Enabled = false;
        Every(100, delegate { Submit.Enabled = !graded && Reason.Text.Trim().Length >= 20 && Array.Exists(Boxes, delegate(CheckBox c) { return c.Checked; }); });
    }
    void Grade() {
        graded = true; Submit.Enabled = false;
        Visit v = F.EnsureVisit();
        for (int i = 0; i < 26; i++) { v.Declared[i] = Boxes[i].Checked; Boxes[i].Enabled = false; }
        Say("Reason graded: adequate.");
        After(1800, delegate { F.Next(); });
    }
    protected override void OnShown(EventArgs e) { base.OnShown(e); Say("Fill it out. All of it. In pen, if you brought one."); }
}

public class NotaryWindow : BaseWindow {
    class Pad : Panel { public Pad() { DoubleBuffered = true; } }
    readonly Pad pad = new Pad();
    readonly List<List<Point>> strokes = new List<List<Point>>();
    public readonly Button Sign; public readonly Label Verdict; public int Attempts; bool busy;
    public NotaryWindow(Flow f) : base(f, "Notary Public", 420, 260) {
        Lbl("Sign below with the mouse:", 15, 10, 300, 18);
        pad.SetBounds(15, 32, 390, 120); pad.BackColor = Color.White; pad.BorderStyle = BorderStyle.Fixed3D; Controls.Add(pad);
        pad.MouseDown += delegate(object s, MouseEventArgs e) { if (!busy) { strokes.Add(new List<Point>()); Ink(e.Location); } };
        pad.MouseMove += delegate(object s, MouseEventArgs e) { if (!busy && e.Button == MouseButtons.Left) Ink(e.Location); };
        pad.Paint += delegate(object s, PaintEventArgs e) {
            foreach (List<Point> p in strokes) if (p.Count > 1) e.Graphics.DrawLines(Pens.DarkBlue, p.ToArray());
        };
        Verdict = Lbl("", 15, 160, 390, 48); Verdict.Font = new Font("Courier New", 10, FontStyle.Bold); Verdict.ForeColor = Color.Maroon;
        Sign = Btn("Notarize", 140, 215, 140, delegate { Judge(); }); Sign.Enabled = false;
    }
    public void Ink(Point p) {
        if (strokes.Count == 0) strokes.Add(new List<Point>());
        strokes[strokes.Count - 1].Add(p); pad.Invalidate();
        int n = 0; foreach (List<Point> s in strokes) n += s.Count;
        Sign.Enabled = !busy && n >= 5;
    }
    void Judge() {
        Sign.Enabled = false; Attempts++;
        strokes.Clear(); pad.Invalidate();
        if (Attempts == 1) {
            F.Rejection = Rules.PickRejection(F.Rnd, F.Rec.LastRejection);
            Verdict.Text = "REJECTED: " + Rules.Rejections[F.Rejection];
            Say(Rules.Rejections[F.Rejection] + " Sign again.");
        } else {
            busy = true;
            Verdict.ForeColor = Color.DarkGreen; Verdict.Text = "Identical to the first. Approved.";
            Say("Identical to the first. Approved.");
            After(2200, delegate { F.Next(); });
        }
    }
    protected override void OnShown(EventArgs e) { base.OnShown(e); Say("The notary will see you. The notary is also me."); }
}

public class CreditWindow : BaseWindow {
    public readonly Button Go;
    public CreditWindow(Flow f) : base(f, "Letter Credit Bureau", 400, 190) {
        Visit v = F.EnsureVisit();
        Lbl("LETTER CREDIT SCORE", 15, 12, 300, 18);
        Lbl(F.Rec.Score.ToString(), 15, 32, 200, 50).Font = new Font("Courier New", 30, FontStyle.Bold);
        Lbl("Outstanding debt: " + Rules.Cu(F.Rec.Debt) + " CU\r\nApproved budget: " + Rules.Cu(v.Budget) + " CU", 15, 86, 360, 32);
        if (F.Rec.Score < 400) Lbl("you qualify for our payment plan. please do not raise your voice.", 15, 122, 370, 18);
        Go = Btn("Accept terms", 135, 148, 130, delegate { F.Next(); });
    }
    protected override void OnShown(EventArgs e) { base.OnShown(e); Say(F.Rec.Score >= 700 ? "Well, look at you." : F.Rec.Score < 500 ? "Mm. Mm-hm. Oh, hon." : "I've seen worse. Today."); }
}

public class ModemWindow : BaseWindow {
    readonly ProgressBar bar = new ProgressBar(); readonly Label status;
    static readonly string[] Msg = { "Dialing 1-800-BIG-CAPS...", "Negotiating V.90 handshake...", "Authenticating uppercase token...", "Compressing shift-state packets...", "Finalizing kernel lock (99%)..." };
    static readonly int[] Pct = { 15, 35, 55, 75, 99 }, Hz = { 440, 1200, 2400, 950, 1800 };
    int i; public int Dials = 1;
    public ModemWindow(Flow f) : base(f, "Dialing Capitalization Mainframe...", 380, 95) {
        status = Lbl("Initializing 56k faxmodem...", 15, 15, 350, 20);
        bar.SetBounds(15, 45, 350, 28); Controls.Add(bar);
        After(600, Step);
    }
    void Step() {
        status.Text = Msg[i]; bar.Value = Pct[i];
        F.Sound.Tones(new[] { Hz[i], Hz[i] * 5 / 4, Hz[i] }, 110);
        if (++i < Msg.Length) { After(700, Step); return; }
        After(3000, delegate {
            if (F.VisitNumber % 5 == 0 && Dials == 1) {
                Dials++; i = 0; bar.Value = 0; status.Text = "NO CARRIER. Redialing...";
                After(2000, Step); return;
            }
            bar.Value = 100; status.Text = "Connected at 28.8 kbps!";
            After(700, delegate { F.Next(); });
        });
    }
}
