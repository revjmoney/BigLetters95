using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

// Holds numbers only. Nothing the user types, signs or pleads ever reaches this class.
public class Record {
    public int Visits, Score = Rules.StartScore, Defaults, Citations, LastRejection = -1;
    public decimal Debt;
    public bool Lost;   // the file existed but could not be read

    public static string DefaultPath {
        get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BigLetters95\\record.txt"); }
    }
    public Record Copy() { return (Record)MemberwiseClone(); }

    public static Record Load(string path) {
        if (!File.Exists(path)) return new Record();
        try {
            Dictionary<string, string> d = new Dictionary<string, string>();
            foreach (string line in File.ReadAllLines(path)) {
                int i = line.IndexOf('=');
                if (i > 0) d[line.Substring(0, i)] = line.Substring(i + 1);
            }
            CultureInfo ci = CultureInfo.InvariantCulture;
            if (d["version"] != "1") throw new FormatException();
            Record r = new Record();
            r.Visits = int.Parse(d["visits"], ci);
            r.Score = int.Parse(d["score"], ci);
            r.Debt = decimal.Parse(d["debt"], ci);
            r.Defaults = int.Parse(d["defaults"], ci);
            r.Citations = int.Parse(d["citations"], ci);
            r.LastRejection = int.Parse(d["last_rejection"], ci);
            if (r.Visits < 0 || r.Debt < 0 || r.Defaults < 0 || r.Citations < 0 || r.Score != Rules.Clamp(r.Score)) throw new FormatException();
            return r;
        } catch (Exception) {
            Record r = new Record(); r.Lost = true; return r;
        }
    }
    public bool Save(string path) {
        try {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            CultureInfo ci = CultureInfo.InvariantCulture;
            File.WriteAllLines(path, new[] {
                "version=1", "visits=" + Visits.ToString(ci), "score=" + Score.ToString(ci), "debt=" + Debt.ToString(ci),
                "defaults=" + Defaults.ToString(ci), "citations=" + Citations.ToString(ci), "last_rejection=" + LastRejection.ToString(ci) });
            return true;
        } catch (Exception) { return false; }
    }
    public static bool Amnesty(string path) {
        try { if (File.Exists(path)) File.Delete(path); return true; } catch (Exception) { return false; }
    }
}
