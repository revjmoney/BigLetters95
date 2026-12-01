using System;
using System.Globalization;

public enum Outcome { None, CapsOff, Zero }

public static class Rules {
    public const int MinScore = 300, MaxScore = 850, StartScore = 600;
    public const decimal MinBudget = 5m, CitationFine = 2m;

    public static int Clamp(int s) { return Math.Max(MinScore, Math.Min(MaxScore, s)); }
    public static decimal BaseBudget(int score) { return score < 500 ? 11m : score < 700 ? 15m : 18m; }
    public static decimal Budget(int score, decimal debt) { return Math.Max(MinBudget, BaseBudget(score) - debt); }
    public static int Settle(int score, Outcome o, int citations) {
        int d = o == Outcome.CapsOff ? 20 : o == Outcome.Zero ? -40 : 0;
        return Clamp(score + d - Math.Min(50, citations * 10));
    }
    public static int WalkOut(int score) { return Clamp(score - 15); }

    public static readonly string[] Rejections = {
        "Insufficient confidence.",
        "Excessive confidence.",
        "Signature appears to have been made by a hand.",
        "Ink is the wrong shade of invisible.",
        "Loops are not up to code. See Loop Code 14(c).",
        "Resembles the signature of a man we are not allowed to discuss.",
        "Signed on a day ending in Y.",
        "Too legible. Please reapply as a doctor.",
        "Lacks a hopeful upstroke.",
        "Our handwriting expert cried.",
        "Signature leans left. This office is nonpartisan.",
        "Mouse was not notarized.",
        "You did not mean it.",
        "Rejected pending a reason.",
        "Already in use by a Gary.",
        "Failed the smell test. Please do not ask how.",
        "Signature was witnessed, but the witness was bored.",
        "We lost it while you were lifting the mouse.",
        "Correct signature, wrong you.",
        "Doris is on break and the stamp was already in my hand."
    };
    // last is -1 when there was none. Never returns last.
    public static int PickRejection(Random r, int last) {
        if (last < 0 || last >= Rejections.Length) return r.Next(Rejections.Length);
        int i = r.Next(Rejections.Length - 1);
        return i >= last ? i + 1 : i;
    }
    public static int BannerLevel(decimal left, decimal budget) {
        decimal p = budget <= 0 ? 0 : left * 100m / budget;
        return p > 66 ? 0 : p > 33 ? 1 : p > 10 ? 2 : 3;
    }
    public static string Cu(decimal d) { return d.ToString("0.00", CultureInfo.InvariantCulture); }
}

public class Market {
    public const decimal Floor = 0.25m, Cap = 5m;
    readonly decimal[] price = new decimal[26];
    readonly Random rnd; readonly Func<DateTime> now;
    int vowelRun; DateTime crashUntil = DateTime.MinValue;

    public Market(Random r, Func<DateTime> clock) {
        rnd = r; now = clock;
        for (int i = 0; i < 26; i++) {
            char c = (char)('A' + i);
            price[i] = c == 'E' ? 2m : IsVowel(c) ? 1.5m : "JQXZ".IndexOf(c) >= 0 ? 0.5m : 1m;
        }
    }
    public static bool IsVowel(char c) { return "AEIOU".IndexOf(c) >= 0; }
    public bool Crashed { get { return now() < crashUntil; } }
    public decimal Price(char c) { return Math.Min(Cap, price[c - 'A'] * (Crashed ? 2m : 1m)); }
    static decimal Bound(decimal d) { return Math.Max(Floor, Math.Min(Cap, Math.Round(d, 2))); }

    // Returns what was charged.
    public decimal Buy(char c, out bool startedCrash) {
        decimal paid = Price(c);
        int i = c - 'A';
        price[i] = Bound(price[i] * 1.10m);
        int j = rnd.Next(25); if (j >= i) j++;
        price[j] = Bound(price[j] * 0.95m);
        vowelRun = IsVowel(c) ? vowelRun + 1 : 0;
        startedCrash = vowelRun >= 5;
        if (startedCrash) { vowelRun = 0; crashUntil = now().AddSeconds(10); }
        return paid;
    }
}

public class Visit {
    public readonly Market Market;
    public readonly decimal Budget;
    public readonly bool[] Declared = new bool[26];
    public readonly int[] Counts = new int[26];
    public decimal Spent;
    public int Citations;
    public bool LastCited, LastCrashed;

    public Visit(decimal budget, Random r, Func<DateTime> clock) { Budget = budget; Market = new Market(r, clock); }
    public decimal Left { get { return Budget - Spent; } }
    public decimal Debt { get { return Left < 0 ? -Left : 0; } }
    public bool Broke { get { return Left <= 0; } }
    public int Letters { get { int n = 0; foreach (int c in Counts) n += c; return n; } }

    public void Type(char c) {
        if (Broke) return;
        bool crash;
        Spent += Market.Buy(c, out crash);
        LastCrashed = crash;
        LastCited = !Declared[c - 'A'];
        if (LastCited) { Citations++; Spent += Rules.CitationFine; }
        Counts[c - 'A']++;
    }
}
