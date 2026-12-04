using System;
using System.Windows.Forms;

public enum AppealResult { None, Granted, Contempt, Expired, Waived }

// Owns the window sequence and every way out of it.
public class Flow {
    public readonly INative Native; public readonly ISound Sound; public readonly Random Rnd; public readonly Func<DateTime> Now;
    public readonly string RecordPath;
    public Record Rec;            // as loaded, never changed during a visit
    public Visit Visit;
    public Outcome Outcome; public AppealResult Appeal;
    public int Rejection = -1;
    public BaseWindow Current; public int Stage;
    public bool Fast, Offscreen, Ended, Settled;
    public string Receipt, EndNote;
    public bool InitialCaps;
    public event Action OnEnd;
    readonly HostForm host;
    bool moving;

    public Flow(INative n, ISound s, string path, Random r, Func<DateTime> now) {
        Native = n; Sound = s; RecordPath = path; Rnd = r; Now = now;
        host = new HostForm(this);
        InitialCaps = n.CapsOn;   // first, so a crash handler always restores the right state
    }
    public int VisitNumber { get { return Rec.Visits + 1; } }
    public int Ms(int ms) { return Fast ? Math.Max(10, ms / 20) : ms; }

    public bool Start() {
        IntPtr h = host.Handle;
        if (Native.RegisterPanic(h)) { Holder = true; Native.HoldOffice(); }
        else if (!Native.OfficeHolds()) { host.Dispose(); Ended = true; return false; }
        else { retry = new Timer(); retry.Interval = 5000; retry.Tick += delegate { TakeKey(); }; retry.Start(); }
        Rec = Record.Load(RecordPath);
        if (InitialCaps) Show(0, new AmnestyWindow(this)); else Next();
        return true;
    }
    public void Next() {
        if (Ended) return;
        int s = Stage + 1;
        if (s == 9 && Outcome != Outcome.Zero) s = 10;
        switch (s) {
            case 1: Show(s, new ReceptionWindow(this)); break;
            case 2: Show(3, new NumberWindow(this)); break;      // steps 2 and 3 share a window
            case 4: Show(s, new Form27BWindow(this)); break;
            case 5: Show(s, new NotaryWindow(this)); break;
            case 6: Show(s, new CreditWindow(this)); break;
            case 7: Show(s, new ModemWindow(this)); break;
            case 8: Show(s, new MarketWindow(this)); break;
            case 9: Show(s, new AppealWindow(this)); break;
            case 10: Show(s, new AuditWindow(this)); break;
            case 11: Show(s, new SurveyWindow(this)); break;
            case 12: Show(s, new ProWindow(this)); break;
            default: Finish(); break;
        }
    }
    public Visit EnsureVisit() {
        if (Visit == null) Visit = new Visit(Rules.Budget(Rec.Score, Rec.Debt), Rnd, Now);
        return Visit;
    }

    void Show(int stage, BaseWindow w) {
        BaseWindow old = Current;
        Stage = stage; Current = w;
        if (Offscreen) { w.StartPosition = FormStartPosition.Manual; w.Location = new System.Drawing.Point(-6000, -6000); w.ShowInTaskbar = false; }
        w.FormClosed += delegate { if (!moving && !Ended && Current == w) UserClosed(); };
        w.Show();
        if (old != null) { moving = true; try { old.Close(); old.Dispose(); } finally { moving = false; } }
    }

    // Any window's X.
    void UserClosed() {
        Native.StopHook(); Sound.Stop();
        if (Stage == 0) { Native.SetCaps(false); End(); return; }
        Native.SetCaps(InitialCaps);
        if (Stage >= 13) { End(); return; }
        if (Stage < 8) {
            Record r = Rec.Copy();
            r.Visits++; r.Score = Rules.WalkOut(r.Score);
            if (Rejection >= 0) r.LastRejection = Rejection;
            r.Save(RecordPath);
            Show(13, new GoodbyeWindow(this));
        } else {
            if (Outcome == Outcome.None) Outcome = Outcome.CapsOff;
            Settle();
            End();
        }
    }
    public Record Projected() {
        Record r = Rec.Copy();
        r.Visits++;
        r.Score = Rules.Settle(Rec.Score, Outcome, Visit.Citations);
        r.Citations += Visit.Citations;
        if (Outcome == Outcome.Zero) r.Defaults++;
        decimal paid = Rules.BaseBudget(Rec.Score) - Visit.Budget;
        r.Debt = Math.Max(0, Rec.Debt - paid) + Visit.Debt;
        if (Rejection >= 0) r.LastRejection = Rejection;
        return r;
    }
    bool Settle() {
        if (Settled) return true;
        Settled = true;
        return Projected().Save(RecordPath);
    }
    void Finish() {
        Native.StopHook(); Native.SetCaps(InitialCaps);
        Receipt = MakeReceipt();
        EndNote = "";
        if (!Settle()) EndNote += "The filing cabinet is jammed. ";
        if (!Native.Copy(Receipt)) EndNote += "The copier is down.";
        Show(13, new GoodbyeWindow(this));
    }
    string MakeReceipt() {
        string a = Appeal == AppealResult.Granted ? "GRANTED (X)" : Appeal == AppealResult.Contempt ? "CONTEMPT OF COURT"
            : Appeal == AppealResult.Expired ? "EXPIRED" : Appeal == AppealResult.Waived ? "WAIVED" : "none filed";
        return string.Format("[FORM 27-B/CAPS, VISIT {0}] {1} capital letters, {2} CU, {3} citations.\r\nScore {4} -> {5}. Appeal: {6}. Served by: Doris.",
            VisitNumber, Visit.Letters, Rules.Cu(Visit.Spent), Visit.Citations, Rec.Score, Projected().Score, a);
    }
    // Ctrl+Alt+Q. Saves nothing, copies nothing. The holder also sends the other Office programs home.
    public void Panic() { if (!Ended) { if (Holder) Native.BroadcastLeave(); Release(); End(); } }
    // Another Office program's Ctrl+Alt+Q.
    public void Leave() { if (!Ended) { Release(); End(); } }
    public bool Holder;
    Timer retry;
    // A listener takes over the key once the holder has gone.
    public void TakeKey() {
        if (Ended || Holder || !Native.RegisterPanic(host.Handle)) return;
        Holder = true; Native.HoldOffice();
        if (retry != null) { retry.Dispose(); retry = null; }
    }

    // Safe to call from a crash handler, more than once.
    public void Release() {
        try { Native.StopHook(); } catch (Exception) { }
        try { Sound.Stop(); } catch (Exception) { }
        try { Native.SetCaps(InitialCaps); } catch (Exception) { }
    }
    public void End() {
        if (Ended) return;
        Ended = true;
        if (retry != null) { retry.Dispose(); retry = null; }
        if (Holder) Native.UnregisterPanic(host.Handle);
        Holder = false;
        BaseWindow w = Current; Current = null;
        if (w != null && !w.IsDisposed) { w.Close(); w.Dispose(); }
        host.Dispose();
        if (OnEnd != null) OnEnd();
    }
    // Hook callbacks only queue work here.
    public bool Listen(Action<Key95> handler) {
        BaseWindow owner = Current;
        return Native.StartHook(delegate(Key95 k) {
            if (k.Injected) return;
            if (host.IsHandleCreated && !host.IsDisposed)
                host.BeginInvoke((Action)delegate { if (!Ended && Current == owner) handler(k); });
        });
    }

    class HostForm : Form {
        readonly Flow f;
        // Never shown. ShowInTaskbar = false would give it a hidden owner, and the Office leave broadcast skips owned windows.
        public HostForm(Flow flow) { f = flow; }
        protected override void WndProc(ref Message m) {
            if (m.Msg == RealNative.WM_HOTKEY) { f.Panic(); return; }
            if (m.Msg != 0 && m.Msg == f.Native.LeaveMessage) { f.Leave(); return; }
            base.WndProc(ref m);
        }
    }
}
