using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

class FakeNative : INative {
    public bool Caps, HotkeyOk = true, HookOk = true, CopyOk = true, PanicRegistered;
    public Action<Key95> Sink; public string Clip; public int Copies;
    public IntPtr Host;
    public bool CapsOn { get { return Caps; } }
    public void SetCaps(bool on) { Caps = on; }
    public bool RegisterPanic(IntPtr h) { Host = h; PanicRegistered = HotkeyOk; return HotkeyOk; }
    public void UnregisterPanic(IntPtr h) { PanicRegistered = false; }
    public bool Office, Held; public int Broadcasts;
    public bool OfficeHolds() { return Office; }
    public void HoldOffice() { Held = true; }
    public void BroadcastLeave() { Broadcasts++; }
    public int LeaveMessage { get { return 0xC0DE; } }
    public bool StartHook(Action<Key95> s) { if (!HookOk) return false; Sink = s; return true; }
    public void StopHook() { Sink = null; }
    public bool Copy(string t) { if (!CopyOk) return false; Clip = t; Copies++; return true; }
    public void Press(int vk, bool mod, bool inj) {
        if (vk == 0x14 && !inj) Caps = !Caps;
        Key95 k = new Key95(); k.Vk = vk; k.Modified = mod; k.Injected = inj;
        if (Sink != null) Sink(k);
        Tests.Pump(15);
    }
    public void Press(int vk) { Press(vk, false, false); }
}
class FakeSound : ISound { public void Say(string t) { } public void Tones(int[] h, int m) { } public void Music() { } public void Stop() { } }

static class Tests {
    const string Canary = "ZQXCANARY please and thank you very much";
    static int fails, passes; static string dir;
    [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h, int m, IntPtr w, IntPtr l);
    static void Ok(bool b, string name) { if (b) passes++; else { fails++; Console.WriteLine("FAIL " + name); } }
    public static void Pump(int ms) { DateTime e = DateTime.Now.AddMilliseconds(ms); do { Application.DoEvents(); System.Threading.Thread.Sleep(2); } while (DateTime.Now < e); }
    static bool Until(Func<bool> c) { DateTime e = DateTime.Now.AddSeconds(20); while (!c() && DateTime.Now < e) Pump(5); return c(); }

    class Rig {
        public FakeNative N = new FakeNative(); public Flow F; public string File_;
        public Rig(string seed) {
            File_ = Path.Combine(dir, Guid.NewGuid().ToString("N"), "record.txt");
            if (seed != null) { Directory.CreateDirectory(Path.GetDirectoryName(File_)); File.WriteAllText(File_, seed); }
        }
        public Rig Go() {
            F = new Flow(N, new FakeSound(), File_, new Random(95), delegate { return DateTime.Now; });
            F.Fast = true; F.Offscreen = true; F.Start(); Pump(20); return this;
        }
        public string Saved { get { return File.Exists(File_) ? File.ReadAllText(File_) : null; } }
        public void Panic() { SendMessage(N.Host, RealNative.WM_HOTKEY, (IntPtr)95, IntPtr.Zero); Pump(5); }   // the real hotkey route
        // Plays until the given stage is on screen. zero: burn the whole budget.
        public bool To(int stage, bool zero) {
            DateTime end = DateTime.Now.AddSeconds(40);
            while (!F.Ended && F.Stage < stage && DateTime.Now < end) { Play(zero); Pump(5); }
            return F.Stage == stage;
        }
        void Play(bool zero) {
            BaseWindow w = F.Current;
            if (w is ReceptionWindow) { ReceptionWindow r = (ReceptionWindow)w; r.Answer.Text = r.Sum.ToString(); SendMessage(r.Eula.Handle, 0x115, (IntPtr)7, IntPtr.Zero); Pump(40); r.Accept.PerformClick(); }
            else if (w is Form27BWindow) { Form27BWindow q = (Form27BWindow)w; q.Boxes[0].Checked = true; q.Reason.Text = Canary; Pump(30); if (F.Current == w) q.Submit.PerformClick(); }
            else if (w is NotaryWindow) { NotaryWindow q = (NotaryWindow)w; if (q.Attempts < 2) { for (int i = 0; i < 6; i++) q.Ink(new Point(i, i)); q.Sign.PerformClick(); } }
            else if (w is CreditWindow) ((CreditWindow)w).Go.PerformClick();
            else if (w is MarketWindow) { if (N.Sink != null) N.Press(zero ? 'B' : 0x14); }
            else if (w is AppealWindow) { AppealWindow a = (AppealWindow)w; if (N.Sink != null) N.Press('X'); else { a.Plea.Text = Canary; Pump(30); if (F.Current == w) a.File.PerformClick(); } }
            else if (w is AuditWindow) ((AuditWindow)w).Go.PerformClick();
            else if (w is SurveyWindow) { ((SurveyWindow)w).Opt[0].Checked = true; ((SurveyWindow)w).Submit.PerformClick(); }
            else if (w is ProWindow) ((ProWindow)w).Done.PerformClick();
        }
    }
    static string Rec(int visits, int score, string debt, int rej) {
        return "version=1\r\nvisits=" + visits + "\r\nscore=" + score + "\r\ndebt=" + debt + "\r\ndefaults=0\r\ncitations=0\r\nlast_rejection=" + rej + "\r\n";
    }

    static void Economy() {
        DateTime t = new DateTime(1995, 8, 24); Func<DateTime> clock = delegate { return t; };
        Market m = new Market(new Random(1), clock); bool crash;
        Ok(m.Price('E') == 2m && m.Price('A') == 1.5m && m.Price('Q') == 0.5m && m.Price('B') == 1m, "starting prices");
        decimal before = 0, after = 0;
        for (char c = 'A'; c <= 'Z'; c++) if (c != 'B') before += m.Price(c);
        Ok(m.Buy('B', out crash) == 1m && m.Price('B') == 1.1m, "charge then raise 10%");
        for (char c = 'A'; c <= 'Z'; c++) if (c != 'B') after += m.Price(c);
        Ok(after < before, "another letter drops");
        for (int i = 0; i < 3000; i++) m.Buy((char)('A' + i % 26), out crash);
        bool inRange = true; for (char c = 'A'; c <= 'Z'; c++) inRange &= m.Price(c) >= 0.25m && m.Price(c) <= 5m;
        Ok(inRange, "floor and cap hold");
        m = new Market(new Random(1), clock);
        for (int i = 0; i < 4; i++) m.Buy('A', out crash);
        m.Buy('B', out crash); m.Buy('A', out crash);
        Ok(!crash && !m.Crashed, "consonant resets vowel run");
        for (int i = 0; i < 4; i++) m.Buy('I', out crash);
        Ok(crash && m.Crashed, "five vowels crash");
        decimal hot = m.Price('D'); t = t.AddSeconds(10.1);
        Ok(!m.Crashed && hot == m.Price('D') * 2, "crash doubles, ends after 10 s");
        Visit v = new Visit(5m, new Random(1), clock);
        v.Declared[1] = true; v.Type('B'); Ok(v.Spent == 1m && v.Citations == 0, "declared letter");
        v.Type('C'); Ok(v.Spent >= 2.9m && v.Citations == 1 && v.LastCited, "citation fine");
        v.Type('D'); Ok(v.Broke && v.Debt == v.Spent - 5m && v.Counts[3] == 1, "overdraft becomes debt, letter counts");
        decimal s = v.Spent; v.Type('E'); Ok(v.Spent == s, "no charges once broke");
        int[] lv = { Rules.BannerLevel(10, 10), Rules.BannerLevel(6.7m, 10), Rules.BannerLevel(6.6m, 10), Rules.BannerLevel(3.4m, 10), Rules.BannerLevel(3.3m, 10), Rules.BannerLevel(1.1m, 10), Rules.BannerLevel(1m, 10), Rules.BannerLevel(-1, 10) };
        Ok(string.Join(",", lv) == "0,0,1,1,2,2,3,3", "banner thresholds");
    }
    static void Score() {
        Ok(Rules.BaseBudget(499) == 11 && Rules.BaseBudget(500) == 15 && Rules.BaseBudget(699) == 15 && Rules.BaseBudget(700) == 18, "budget boundaries");
        Ok(Rules.Budget(600, 4) == 11 && Rules.Budget(600, 99) == 5, "debt and floor");
        Ok(Rules.Settle(600, Outcome.CapsOff, 0) == 620 && Rules.Settle(600, Outcome.Zero, 0) == 560, "outcomes");
        Ok(Rules.Settle(600, Outcome.CapsOff, 2) == 600 && Rules.Settle(600, Outcome.CapsOff, 9) == 570, "citations, 50 at most");
        Ok(Rules.WalkOut(600) == 585 && Rules.WalkOut(305) == 300 && Rules.Settle(845, Outcome.CapsOff, 0) == 850, "walk out and limits");
    }
    static void Notary() {
        Random r = new Random(3); HashSet<int> seen = new HashSet<int>(); int last = -1; bool rep = false;
        for (int i = 0; i < 5000; i++) { int n = Rules.PickRejection(r, last); rep |= n == last; seen.Add(n); last = n; }
        Ok(Rules.Rejections.Length == 20 && seen.Count == 20, "all 20 reasons reachable"); Ok(!rep, "no consecutive repeat");
        Rig g = new Rig(Rec(1, 600, "0", 7)).Go(); g.To(5, false);
        NotaryWindow w = (NotaryWindow)g.F.Current;
        for (int i = 0; i < 6; i++) w.Ink(new Point(i, i));
        w.Sign.PerformClick();
        Ok(w.Verdict.Text.StartsWith("REJECTED") && g.F.Stage == 5 && g.F.Rejection != 7, "first signature rejected");
        Ok(!w.Sign.Enabled, "must sign again");
        for (int i = 0; i < 6; i++) w.Ink(new Point(i, i));
        w.Sign.PerformClick();
        Ok(w.Verdict.Text == "Identical to the first. Approved.", "second approved");
        Ok(Until(delegate { return g.F.Stage == 6; }), "moves on"); g.Panic();
    }
    static readonly int[] Stages = { 1, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13 };
    static void PanicEverywhere() {
        foreach (int s in Stages) foreach (bool late in new[] { false, true }) {
            if (s == 13) continue;   // record and receipt are already delivered by then
            Rig g = new Rig(Rec(2, 600, "0", 3)).Go(); string was = g.Saved;
            Ok(g.To(s, true), "reach " + s); if (late && s != 7) Pump(60);
            if (s == 8) { Until(delegate { return g.N.Sink != null; }); Ok(g.N.Caps, "market caps on"); g.N.Press('B'); }
            if (s == 9) { AppealWindow a = (AppealWindow)g.F.Current; a.Plea.Text = Canary; Pump(30); a.File.PerformClick(); Ok(g.N.Caps && g.N.Sink != null, "appeal live"); }
            g.Panic(); Pump(150);
            Ok(g.F.Ended && !g.N.Caps && g.N.Sink == null && !g.N.PanicRegistered, "panic releases at " + s);
            Ok(g.Saved == was && g.N.Copies == 0, "panic saves and copies nothing at " + s);
        }
        Rig z = new Rig(null); z.N.Caps = true; z.Go(); Ok(!z.N.Caps && z.N.Clip == AmnestyWindow.Slip, "amnesty");
        z.Panic(); Ok(z.N.Caps, "panic at amnesty puts Caps Lock back on");
        Rig h = new Rig(null); h.N.HotkeyOk = false; h.Go(); Ok(h.F.Ended && h.F.Current == null, "no hotkey, no start");
    }
    static void SharedQuit() {
        Rig a = new Rig(null).Go();
        Ok(a.F.Holder && a.N.Held && a.N.PanicRegistered, "first Office program holds the key");
        a.Panic(); Ok(a.F.Ended && a.N.Broadcasts == 1, "holder's Ctrl+Alt+Q sends everyone home");
        Rig b = new Rig(null); b.N.HotkeyOk = false; b.N.Office = true; b.Go();
        Ok(!b.F.Ended && !b.F.Holder && !b.N.Held && b.F.Current != null, "starts as a listener when an Office program holds the key");
        b.N.HotkeyOk = true; b.F.TakeKey(); Ok(b.F.Holder && b.N.Held && b.N.PanicRegistered, "listener takes the key once it is free");
        b.Panic(); Ok(b.F.Ended && b.N.Broadcasts == 1, "new holder broadcasts");
        Rig c = new Rig(Rec(2, 600, "0", 3)); c.N.HotkeyOk = false; c.N.Office = true; c.Go(); string was = c.Saved;
        Ok(c.To(8, true), "listener reaches the market"); Until(delegate { return c.N.Sink != null; });
        SendMessage(c.N.Host, 0xC0DE, IntPtr.Zero, IntPtr.Zero); Pump(150);
        Ok(c.F.Ended && !c.N.Caps && c.N.Sink == null && c.N.Broadcasts == 0, "leave message releases everything and does not echo");
        Ok(c.Saved == was && c.N.Copies == 0, "leave message saves and copies nothing");
        Rig d = new Rig(null); d.N.HotkeyOk = true; d.Go(); SendMessage(d.N.Host, 0xC0DE, IntPtr.Zero, IntPtr.Zero); Pump(20);
        Ok(d.F.Ended && !d.N.PanicRegistered && d.N.Broadcasts == 0, "holder leaves on another program's broadcast too");
    }
    static void CloseEverywhere() {
        foreach (int s in Stages) {
            Rig g = new Rig(Rec(2, 600, "0", 3)).Go();
            Ok(g.To(s, true), "reach " + s);
            int copies = g.N.Copies;
            g.F.Current.Close(); Pump(60);
            Ok(!g.N.Caps && g.N.Sink == null, "X releases at " + s);
            Ok(g.N.Copies == copies, "X copies nothing at " + s);
            if (s < 8) { Ok(g.Saved.Contains("score=585") && g.F.Current is GoodbyeWindow, "walk out at " + s); g.F.Current.Close(); Pump(20); }
            else Ok(g.Saved.Contains("visits=3"), "late close settles at " + s);
            Ok(g.F.Ended && !g.N.PanicRegistered, "X ends at " + s);
        }
    }
    static void Keys() {
        Rig g = new Rig(null).Go(); g.To(8, false); Until(delegate { return g.N.Sink != null; });
        g.N.Press('A', true, false); g.N.Press('A', false, true);
        Ok(g.F.Visit.Letters == 0, "modified and injected keys are free");
        g.N.Press(0x14, false, true); Ok(g.N.Sink != null, "injected Caps Lock ignored");
        g.N.Press('A'); Ok(g.F.Visit.Letters == 1 && g.F.Visit.Citations == 0, "letter counts");
        g.N.Press(0x14); Pump(260); Ok(g.F.Outcome == Outcome.CapsOff && !g.N.Caps && g.N.Sink == null, "Caps Lock stops at once");
        Ok(Until(delegate { return g.F.Stage == 10; }), "skips court with budget left"); g.Panic();
        Rig n = new Rig(null); n.N.HookOk = false; n.Go(); n.To(8, false);
        Ok(Until(delegate { return n.F.Stage == 10; }) && !n.N.Caps, "hook failure ends market safely"); n.Panic();
    }
    static void Court() {
        object[][] cases = { new object[] { (int)'X', AppealResult.Granted }, new object[] { (int)'Y', AppealResult.Contempt }, new object[] { 0x14, AppealResult.Waived }, new object[] { 0, AppealResult.Expired } };
        foreach (object[] c in cases) {
            Rig g = new Rig(null).Go(); g.To(9, true);
            Ok(g.F.Outcome == Outcome.Zero && !g.N.Caps, "toner cutoff");
            AppealWindow a = (AppealWindow)g.F.Current; a.Plea.Text = "short"; Pump(30); Ok(!a.File.Enabled, "short plea refused");
            a.Plea.Text = Canary; Pump(30); a.File.PerformClick(); Ok(g.N.Caps, "court turns Caps Lock on");
            if ((int)c[0] != 0) g.N.Press((int)c[0]);
            Ok(Until(delegate { return g.F.Stage == 10; }), "court ends");
            Ok(g.F.Appeal == (AppealResult)c[1] && !g.N.Caps && g.N.Sink == null, "ruling " + c[1]);
            g.Panic();
        }
    }
    static void Records() {
        foreach (string bad in new[] { "", "garbage", "version=1\r\nscore=abc", Rec(1, 9999, "0", 0), Rec(1, 600, "-5", 0) }) {
            Rig g = new Rig(bad).Go(); Ok(g.F.Rec.Lost && g.F.Rec.Score == 600, "corrupt record: " + bad.Length); g.Panic();
        }
        Record r = new Record(); r.Debt = 3.25m; r.Score = 512; r.LastRejection = 4; string p = Path.Combine(dir, "rt.txt");
        Ok(r.Save(p) && Record.Load(p).Debt == 3.25m && Record.Load(p).Score == 512 && Record.Load(p).LastRejection == 4, "round trip");
        Ok(Record.Amnesty(p) && !File.Exists(p), "amnesty deletes");
        Rig o = new Rig(Rec(1, 600, "0", 0)).Go(); File.SetAttributes(o.File_, FileAttributes.ReadOnly);
        Ok(o.To(13, false) && o.F.EndNote.Contains("jammed"), "read-only record still finishes"); File.SetAttributes(o.File_, FileAttributes.Normal); o.Panic();
        Rig d = new Rig(Rec(1, 600, "12", 0)).Go(); d.To(13, false);
        Ok(d.F.Visit.Budget == 5m && Record.Load(d.File_).Debt == 2m, "unpaid debt carries over"); d.Panic();
    }
    static void Whole() {
        Rig g = new Rig(null).Go(); Ok(g.To(13, true), "full visit");
        Ok(g.F.Receipt.Contains("VISIT 1") && g.F.Receipt.Contains("GRANTED (X)") && g.N.Clip == g.F.Receipt && g.N.Copies == 1, "receipt once");
        foreach (string f in Directory.GetFiles(dir, "*", SearchOption.AllDirectories)) Ok(!File.ReadAllText(f).Contains("CANARY"), "canary file");
        Ok(!g.F.Receipt.Contains("CANARY") && g.Saved.Split('\n').Length == 8, "canary receipt, only known fields");
        Record r = Record.Load(g.File_); Ok(r.Visits == 1 && r.Defaults == 1 && r.LastRejection == g.F.Rejection && r.Citations == g.F.Visit.Citations, "record contents");
        Console.WriteLine(g.F.Receipt);
        g.F.Current.Close(); Ok(g.F.Ended, "leave");
        Rig c = new Rig(null); c.N.CopyOk = false; c.Go(); Ok(c.To(13, false) && c.F.EndNote == "The copier is down.", "copier down"); c.Panic();
        Rig m = new Rig(Rec(4, 600, "0", 0)).Go(); m.To(7, false); ModemWindow w = (ModemWindow)m.F.Current;
        Until(delegate { return m.F.Stage == 8; }); Ok(w.Dials == 2, "fifth visit redials"); m.Panic();
        Rig s = new Rig(null).Go(); s.To(11, false); SurveyWindow sv = (SurveyWindow)s.F.Current; int en = 0; foreach (RadioButton b in sv.Opt) if (b.Enabled) en++;
        Ok(en == 1 && sv.Opt[0].Enabled, "survey"); s.Panic();
    }
    // Speech that throws at any point must never escape RealSound. Nothing here plays sound.
    static void Sound() {
        Ok(RealSound.Wave(new[] { 440, 0 }, 100, 0.1).Length == 44 + 2 * 2205 * 2, "wav size");
        Ok(RealSound.Syllables("Number") == 2 && RealSound.Syllables("") == 1, "syllables");
        RealSound s = new RealSound(); s.Stop(); GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); Ok(true, "finalizers survive");
        object v = typeof(RealSound).GetField("voice", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(s);
        Console.WriteLine("voice on this PC: " + (v == null ? "mumble fallback" : "speech"));
    }
    // Pictures of every window for a visual check, drawn without showing anything on screen.
    static void Shots(string to) {
        Rig g = new Rig(Rec(2, 390, "3", 3)).Go();
        foreach (int s in Stages) {
            g.To(s, true); Pump(s == 4 || s == 5 || s == 8 || s == 10 ? 1500 : s == 13 ? 400 : 30); if (s == 7 && g.F.Stage != 7) continue;
            BaseWindow w = g.F.Current;
            using (Bitmap b = new Bitmap(w.Width, w.Height)) { w.DrawToBitmap(b, new Rectangle(0, 0, w.Width, w.Height)); b.Save(Path.Combine(to, s.ToString("00") + ".png")); }
        }
        g.F.Current.Close();
    }
    [STAThread]
    static int Main(string[] args) {
        dir = Path.Combine(Path.GetTempPath(), "bl95_" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(dir);
        Application.EnableVisualStyles();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        try {
            if (args.Length == 2 && args[0] == "/shots") { Shots(args[1]); return 0; }
            Action[] all = { Economy, Score, Notary, PanicEverywhere, SharedQuit, CloseEverywhere, Keys, Court, Records, Whole, Sound };
            foreach (Action a in all) { try { a(); } catch (Exception e) { fails++; Console.WriteLine("FAIL " + a.Method.Name + ": " + e); } Console.WriteLine("ran " + a.Method.Name); }
        } finally { try { Directory.Delete(dir, true); } catch (Exception) { } }
        Console.WriteLine(passes + " passed, " + fails + " failed");
        return fails == 0 ? 0 : 1;
    }
}
