using System;
using System.IO;
using System.Media;
using System.Runtime.CompilerServices;

public interface ISound { void Say(string text); void Tones(int[] hz, int ms); void Music(); void Stop(); }

public class RealSound : ISound {
    const int Rate = 22050;
    SoundPlayer player; MemoryStream data;
    IVoice voice;

    public RealSound() { try { voice = MakeVoice(); } catch (Exception) { voice = null; } }
    // Separate method so a missing or broken speech assembly fails inside the try above.
    [MethodImpl(MethodImplOptions.NoInlining)]
    static IVoice MakeVoice() { return new Sapi(); }

    public static int Syllables(string s) {
        int n = 0; bool inside = false;
        foreach (char ch in s.ToLowerInvariant()) {
            bool v = "aeiouy".IndexOf(ch) >= 0;
            if (v && !inside) n++;
            inside = v;
        }
        return Math.Max(1, Math.Min(30, n));
    }
    public void Say(string text) {
        Stop();
        if (voice != null) {
            try { voice.Speak(text); return; } catch (Exception) { voice = null; }
        }
        int n = Syllables(text);
        int[] hz = new int[n];
        for (int i = 0; i < n; i++) hz[i] = 105 + (i * 37 + text.Length * 11) % 55;
        Play(Wave(hz, 95, 0.12), false);
    }
    public void Tones(int[] hz, int ms) { Play(Wave(hz, ms, 0.10), false); }
    public void Music() {
        // Original loop: aimless, slightly hopeful, never resolves.
        int[] m = { 262, 0, 330, 294, 0, 349, 330, 0, 220, 0, 277, 294, 0, 262, 247, 0 };
        Play(Wave(m, 260, 0.06), true);
    }
    public void Stop() {
        try { if (voice != null) voice.Cancel(); } catch (Exception) { voice = null; }
        try { if (player != null) player.Stop(); } catch (Exception) { }
    }
    void Play(byte[] wav, bool loop) {
        try {
            if (player != null) player.Stop();
            data = new MemoryStream(wav);
            player = new SoundPlayer(data);
            if (loop) player.PlayLooping(); else player.Play();
        } catch (Exception) { }
    }
    public static byte[] Wave(int[] hz, int ms, double vol) {
        int per = Rate * ms / 1000, total = per * hz.Length;
        MemoryStream s = new MemoryStream();
        BinaryWriter w = new BinaryWriter(s);
        w.Write("RIFF".ToCharArray()); w.Write(36 + total * 2); w.Write("WAVEfmt ".ToCharArray());
        w.Write(16); w.Write((short)1); w.Write((short)1); w.Write(Rate); w.Write(Rate * 2); w.Write((short)2); w.Write((short)16);
        w.Write("data".ToCharArray()); w.Write(total * 2);
        foreach (int f in hz)
            for (int i = 0; i < per; i++) {
                double env = Math.Min(1.0, Math.Min(i, per - i) / (per * 0.2));
                double v = f == 0 ? 0 : (Math.Sin(2 * Math.PI * f * i / Rate) + 0.35 * Math.Sin(6 * Math.PI * f * i / Rate)) / 1.35;
                w.Write((short)(v * env * vol * 32767));
            }
        w.Flush();
        return s.ToArray();
    }
}

interface IVoice { void Speak(string s); void Cancel(); }
class Sapi : IVoice {
    readonly System.Speech.Synthesis.SpeechSynthesizer synth = new System.Speech.Synthesis.SpeechSynthesizer();
    public Sapi() { synth.Rate = -3; synth.SetOutputToDefaultAudioDevice(); if (synth.GetInstalledVoices().Count == 0) throw new InvalidOperationException(); }
    public void Speak(string s) { synth.SpeakAsync(s); }
    public void Cancel() { synth.SpeakAsyncCancelAll(); }
}
