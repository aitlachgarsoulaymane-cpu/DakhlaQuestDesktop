using System.Collections;
using System.Media;
using System.Reflection;
using DakhlaQuest.Models;

namespace DakhlaQuest.Audio;

/// <summary>
/// Moteur audio 100 % autonome en C# (.NET 10) générant de véritables flux WAV PCM 16-bit :
/// - Synthèse physique Karplus-Strong pour le luth Tidinit et la harpe Ardin (avec glissando modal)
/// - Groove sahraoui 12/8 au tambour Tbal (Doum profond, Tak sec, Sak léger)
/// - Vagues de la lagune de Dakhla (bruit rose modulé par LFO)
/// - Synthèse vocale Hassanie & multilingue via Windows SAPI5 intégré (zéro NuGet requis)
/// </summary>
public sealed class HassaniAudioEngine : IDisposable
{
    private const int SampleRate = 22050;

    private readonly object _sync = new();
    private readonly Dictionary<SoundscapeMode, float[]> _cachedLoops = new();
    private readonly Dictionary<string, byte[]> _cachedNotes = new();

    private SoundPlayer? _loopPlayer;
    private MemoryStream? _loopStream;
    private SoundPlayer? _sfxPlayer;
    private MemoryStream? _sfxStream;

    private SoundscapeMode _mode = SoundscapeMode.Azawan;
    private double _volume = 0.55;
    private bool _isMusicPlaying;
    private bool _sfxMuted;

    public bool IsMusicPlaying => _isMusicPlaying;
    public SoundscapeMode CurrentMode => _mode;
    public int VolumePercent => (int)Math.Round(_volume * 100);
    public bool IsSfxMuted => _sfxMuted;

    public void SetSfxMuted(bool muted) => _sfxMuted = muted;

    public void StartMusic()
    {
        _isMusicPlaying = true;
        RestartLoopAsync();
    }

    public void StopMusic()
    {
        _isMusicPlaying = false;
        lock (_sync)
        {
            try
            {
                _loopPlayer?.Stop();
                _loopPlayer?.Dispose();
                _loopPlayer = null;
                _loopStream?.Dispose();
                _loopStream = null;
            }
            catch
            {
                // Ignorer si périphérique audio indisponible
            }
        }
    }

    public void ToggleMusic()
    {
        if (_isMusicPlaying) StopMusic();
        else StartMusic();
    }

    public void SetMode(SoundscapeMode nextMode)
    {
        if (_mode == nextMode) return;
        _mode = nextMode;
        if (_isMusicPlaying)
        {
            RestartLoopAsync();
        }
    }

    public void SetVolumePercent(int percent)
    {
        double clamped = Math.Clamp(percent, 5, 100) / 100.0;
        if (Math.Abs(clamped - _volume) < 0.01) return;
        _volume = clamped;
        if (_isMusicPlaying)
        {
            RestartLoopAsync();
        }
    }

    public void PlayTidinitNote(double freqHz, bool glissando = true)
    {
        if (_sfxMuted) return;
        string key = $"tid:{freqHz:F2}:{glissando}";
        byte[] wav;
        lock (_sync)
        {
            if (!_cachedNotes.TryGetValue(key, out wav!))
            {
                float[] pcm = SynthesizeTidinitPluck(freqHz, 1.35, glissando ? 0.89 : 1.0, 0.72);
                ApplySimpleKhaimaReverb(pcm, 0.19, 0.24);
                wav = EncodePcm16Wav(pcm, 0.88);
                _cachedNotes[key] = wav;
            }
        }
        PlayOneShotBytes(wav);
    }

    public void PlayTbalHit(string zone)
    {
        if (_sfxMuted) return;
        string norm = string.Equals(zone, "tak", StringComparison.OrdinalIgnoreCase) ? "tak" : "doum";
        string key = $"tbal:{norm}";
        byte[] wav;
        lock (_sync)
        {
            if (!_cachedNotes.TryGetValue(key, out wav!))
            {
                float[] pcm = new float[(int)(SampleRate * 0.45)];
                if (norm == "doum") AddTbalDoum(pcm, 0, 0.85f);
                else AddTbalTak(pcm, 0, 0.72f);
                ApplySimpleKhaimaReverb(pcm, 0.14, 0.18);
                wav = EncodePcm16Wav(pcm, 0.92);
                _cachedNotes[key] = wav;
            }
        }
        PlayOneShotBytes(wav);
    }

    public void PlayGentleChime()
    {
        if (_sfxMuted) return;
        const string key = "sfx:chime";
        byte[] wav;
        lock (_sync)
        {
            if (!_cachedNotes.TryGetValue(key, out wav!))
            {
                float[] pcm = SynthesizeTidinitPluck(440.0, 0.75, 0.94, 0.55);
                ApplySimpleKhaimaReverb(pcm, 0.16, 0.20);
                wav = EncodePcm16Wav(pcm, 0.75);
                _cachedNotes[key] = wav;
            }
        }
        PlayOneShotBytes(wav);
    }

    public void PlayPearlSfx()
    {
        if (_sfxMuted) return;
        const string key = "sfx:pearl";
        byte[] wav;
        lock (_sync)
        {
            if (!_cachedNotes.TryGetValue(key, out wav!))
            {
                float[] pcm = new float[(int)(SampleRate * 0.42)];
                MixAt(pcm, SynthesizeTidinitPluck(587.33, 0.25, 1.0, 0.55), 0);
                MixAt(pcm, SynthesizeTidinitPluck(880.0, 0.30, 1.0, 0.55), (int)(SampleRate * 0.08));
                wav = EncodePcm16Wav(pcm, 0.80);
                _cachedNotes[key] = wav;
            }
        }
        PlayOneShotBytes(wav);
    }

    public void PlayWindBoostOrChimeCompat() => PlayPearlSfx();

    public void PlaySandbarBumpSfx()
    {
        if (_sfxMuted) return;
        const string key = "sfx:bump";
        byte[] wav;
        lock (_sync)
        {
            if (!_cachedNotes.TryGetValue(key, out wav!))
            {
                float[] pcm = new float[(int)(SampleRate * 0.28)];
                AddTbalDoum(pcm, 0, 0.75f);
                wav = EncodePcm16Wav(pcm, 0.85);
                _cachedNotes[key] = wav;
            }
        }
        PlayOneShotBytes(wav);
    }

    public void PlayVictoryFanfare()
    {
        if (_sfxMuted) return;
        const string key = "sfx:victory";
        byte[] wav;
        lock (_sync)
        {
            if (!_cachedNotes.TryGetValue(key, out wav!))
            {
                float[] pcm = new float[(int)(SampleRate * 1.65)];
                MixAt(pcm, SynthesizeTidinitPluck(293.66, 0.55, 1.0, 0.45), 0);
                MixAt(pcm, SynthesizeTidinitPluck(349.23, 0.55, 1.0, 0.45), (int)(SampleRate * 0.14));
                MixAt(pcm, SynthesizeTidinitPluck(440.00, 0.65, 1.0, 0.48), (int)(SampleRate * 0.28));
                MixAt(pcm, SynthesizeTidinitPluck(587.33, 1.05, 0.92, 0.58), (int)(SampleRate * 0.44));
                AddTbalDoum(pcm, (int)(SampleRate * 0.44), 0.55f);
                ApplySimpleKhaimaReverb(pcm, 0.22, 0.26);
                wav = EncodePcm16Wav(pcm, 0.85);
                _cachedNotes[key] = wav;
            }
        }
        PlayOneShotBytes(wav);
    }

    public void PlayAzawanDemoPhrase()
    {
        if (_sfxMuted) return;
        const string key = "sfx:azawan_demo";
        byte[] wav;
        lock (_sync)
        {
            if (!_cachedNotes.TryGetValue(key, out wav!))
            {
                float[] pcm = new float[(int)(SampleRate * 2.8)];
                MixAt(pcm, SynthesizeTidinitPluck(293.66, 0.9, 0.90, 0.55), 0);
                AddTbalDoum(pcm, (int)(SampleRate * 0.04), 0.50f);
                MixAt(pcm, SynthesizeTidinitPluck(349.23, 0.8, 0.92, 0.52), (int)(SampleRate * 0.42));
                MixAt(pcm, SynthesizeTidinitPluck(392.00, 0.8, 0.92, 0.55), (int)(SampleRate * 0.84));
                AddTbalTak(pcm, (int)(SampleRate * 0.98), 0.42f);
                MixAt(pcm, SynthesizeTidinitPluck(440.00, 0.9, 0.93, 0.58), (int)(SampleRate * 1.26));
                MixAt(pcm, SynthesizeTidinitPluck(392.00, 0.7, 1.0, 0.48), (int)(SampleRate * 1.68));
                MixAt(pcm, SynthesizeTidinitPluck(293.66, 0.85, 0.92, 0.58), (int)(SampleRate * 2.08));
                AddTbalDoum(pcm, (int)(SampleRate * 2.10), 0.55f);
                ApplySimpleKhaimaReverb(pcm, 0.22, 0.26);
                wav = EncodePcm16Wav(pcm, 0.85);
                _cachedNotes[key] = wav;
            }
        }
        PlayOneShotBytes(wav);
    }

    private readonly object _voiceLock = new();
    private CancellationTokenSource? _voiceCts;

    public void StopVoice()
    {
        lock (_voiceLock)
        {
            _voiceCts?.Cancel();
            _voiceCts?.Dispose();
            _voiceCts = null;
        }
    }

    public void SpeakHassaniWord(HassaniWord word, AppLanguage lang, bool includeMeaning = true)
    {
        if (_sfxMuted) return;
        PlayGentleChime();
        string meaning = lang switch
        {
            AppLanguage.Ar => string.IsNullOrWhiteSpace(word.ArabicMeaning) ? word.Arabic : word.ArabicMeaning,
            AppLanguage.En => string.IsNullOrWhiteSpace(word.English) ? word.French : word.English,
            _ => word.French
        };
        string arabicText = string.IsNullOrWhiteSpace(word.SpokenArabic) ? word.Arabic : word.SpokenArabic;
        string phoneticText = string.IsNullOrWhiteSpace(word.SpokenPhonetic) ? word.Phonetic : word.SpokenPhonetic;
        SpeakHassaniInternal(arabicText, phoneticText, includeMeaning ? meaning : null, lang);
    }

    public void SpeakHassaniCue(string cueText, string? meaningText, AppLanguage lang)
    {
        if (_sfxMuted) return;
        PlayGentleChime();
        string[] parts = cueText.Split('·', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        string phonetic = parts.Length > 0 ? parts[0] : cueText;
        string arabic = parts.Length > 1 ? parts[1] : cueText;
        SpeakHassaniInternal(arabic, phonetic, meaningText, lang);
    }

    private void SpeakHassaniInternal(string arabicText, string phoneticText, string? meaning, AppLanguage meaningLang)
    {
        CancellationToken token;
        lock (_voiceLock)
        {
            _voiceCts?.Cancel();
            _voiceCts?.Dispose();
            _voiceCts = new CancellationTokenSource();
            token = _voiceCts.Token;
        }

        var th = new Thread(() =>
        {
            try
            {
                var sapiType = Type.GetTypeFromProgID("SAPI.SpVoice");
                if (sapiType == null) return;
                object? voice = Activator.CreateInstance(sapiType);
                if (voice == null) return;

                try
                {
                    int vol = Math.Clamp((int)Math.Round(_volume * 100) + 15, 45, 100);
                    sapiType.InvokeMember("Volume", BindingFlags.SetProperty, null, voice, new object[] { vol });

                    object? arToken = FindSapiVoice(sapiType, voice, "ar");
                    object? frToken = FindSapiVoice(sapiType, voice, "fr");
                    object? enToken = FindSapiVoice(sapiType, voice, "en");

                    if (token.IsCancellationRequested) return;

                    if (arToken != null && !string.IsNullOrWhiteSpace(arabicText))
                    {
                        SetSapiVoice(sapiType, voice, arToken);
                        sapiType.InvokeMember("Rate", BindingFlags.SetProperty, null, voice, new object[] { -1 });
                        sapiType.InvokeMember("Speak", BindingFlags.InvokeMethod, null, voice, new object[] { arabicText, 0 });
                    }
                    else if (!string.IsNullOrWhiteSpace(phoneticText))
                    {
                        if (frToken != null) SetSapiVoice(sapiType, voice, frToken);
                        sapiType.InvokeMember("Rate", BindingFlags.SetProperty, null, voice, new object[] { -2 });
                        sapiType.InvokeMember("Speak", BindingFlags.InvokeMethod, null, voice, new object[] { phoneticText.Replace("-", " "), 0 });
                    }

                    if (!token.IsCancellationRequested && !string.IsNullOrWhiteSpace(meaning))
                    {
                        if (meaningLang == AppLanguage.Ar && arToken != null)
                        {
                            SetSapiVoice(sapiType, voice, arToken);
                            sapiType.InvokeMember("Rate", BindingFlags.SetProperty, null, voice, new object[] { 0 });
                            sapiType.InvokeMember("Speak", BindingFlags.InvokeMethod, null, voice, new object[] { meaning, 0 });
                        }
                        else if (meaningLang == AppLanguage.En)
                        {
                            if (enToken != null) SetSapiVoice(sapiType, voice, enToken);
                            sapiType.InvokeMember("Rate", BindingFlags.SetProperty, null, voice, new object[] { 0 });
                            sapiType.InvokeMember("Speak", BindingFlags.InvokeMethod, null, voice, new object[] { meaning, 0 });
                        }
                        else if (meaningLang == AppLanguage.Fr)
                        {
                            if (frToken != null) SetSapiVoice(sapiType, voice, frToken);
                            sapiType.InvokeMember("Rate", BindingFlags.SetProperty, null, voice, new object[] { 0 });
                            sapiType.InvokeMember("Speak", BindingFlags.InvokeMethod, null, voice, new object[] { meaning, 0 });
                        }
                    }
                }
                finally
                {
                    if (System.Runtime.InteropServices.Marshal.IsComObject(voice))
                    {
                        System.Runtime.InteropServices.Marshal.ReleaseComObject(voice);
                    }
                }
            }
            catch
            {
                // Repli silencieux si SAPI5 est indisponible sur le poste
            }
        })
        {
            IsBackground = true
        };
        th.SetApartmentState(ApartmentState.STA);
        th.Start();
    }

    private static object? FindSapiVoice(Type sapiType, object voice, string langPrefix)
    {
        try
        {
            object? tokens = sapiType.InvokeMember("GetVoices", BindingFlags.InvokeMethod, null, voice, null);
            if (tokens is not IEnumerable enumerable) return null;

            foreach (object tok in enumerable)
            {
                string? desc = tok.GetType().InvokeMember("GetDescription", BindingFlags.InvokeMethod, null, tok, null)?.ToString();
                string? langAttr = null;
                try
                {
                    langAttr = tok.GetType().InvokeMember("GetAttribute", BindingFlags.InvokeMethod, null, tok, new object[] { "Language" })?.ToString();
                }
                catch { /* Attribut optionnel */ }

                string combined = ((desc ?? "") + " " + (langAttr ?? "")).ToLowerInvariant();
                if (langPrefix == "ar" && (combined.Contains("arabic") || combined.Contains("naayf") || combined.Contains("hoda") ||
                    combined.Contains("laila") || combined.Contains("tarik") || combined.Contains("salma") ||
                    langAttr is "401" or "1801" or "C01" or "3801" or "801" or "1401"))
                    return tok;

                if (langPrefix == "fr" && (combined.Contains("french") || combined.Contains("français") || combined.Contains("hortense") ||
                    combined.Contains("paul") || combined.Contains("julie") || langAttr is "40C" or "80C" or "C0C"))
                    return tok;

                if (langPrefix == "en" && (combined.Contains("english") || combined.Contains("zira") || combined.Contains("david") ||
                    combined.Contains("mark") || combined.Contains("hazel") || langAttr is "409" or "809" or "1009"))
                    return tok;
            }
        }
        catch { /* Ignorer */ }
        return null;
    }

    private static void SetSapiVoice(Type sapiType, object voice, object tokenObj)
    {
        try
        {
            sapiType.InvokeMember("Voice", BindingFlags.PutRefDispProperty, null, voice, new object[] { tokenObj });
        }
        catch
        {
            sapiType.InvokeMember("Voice", BindingFlags.SetProperty, null, voice, new object[] { tokenObj });
        }
    }

    private void RestartLoopAsync()
    {
        SoundscapeMode targetMode = _mode;
        double targetVol = _volume;

        Task.Run(() =>
        {
            float[] rawLoop;
            lock (_sync)
            {
                if (!_cachedLoops.TryGetValue(targetMode, out rawLoop!))
                {
                    rawLoop = BuildSoundscapeLoop(targetMode);
                    _cachedLoops[targetMode] = rawLoop;
                }
            }

            if (!_isMusicPlaying || _mode != targetMode) return;
            byte[] wav = EncodePcm16Wav(rawLoop, targetVol);

            lock (_sync)
            {
                if (!_isMusicPlaying || _mode != targetMode) return;
                try
                {
                    _loopPlayer?.Stop();
                    _loopPlayer?.Dispose();
                    _loopStream?.Dispose();

                    _loopStream = new MemoryStream(wav, writable: false);
                    _loopPlayer = new SoundPlayer(_loopStream);
                    _loopPlayer.Load();
                    _loopPlayer.PlayLooping();
                }
                catch
                {
                    // Ignorer si aucun périphérique de sortie Windows actif
                }
            }
        });
    }

    private void PlayOneShotBytes(byte[] wav)
    {
        Task.Run(() =>
        {
            lock (_sync)
            {
                try
                {
                    _sfxPlayer?.Stop();
                    _sfxPlayer?.Dispose();
                    _sfxStream?.Dispose();

                    _sfxStream = new MemoryStream(wav, writable: false);
                    _sfxPlayer = new SoundPlayer(_sfxStream);
                    _sfxPlayer.Load();
                    _sfxPlayer.Play();
                }
                catch
                {
                    // Ignorer si périphérique audio indisponible
                }
            }
        });
    }

    private static float[] BuildSoundscapeLoop(SoundscapeMode mode)
    {
        const double barSec = 3.2;
        const int barCount = 8;
        int totalSamples = (int)(SampleRate * barSec * barCount);
        var mix = new float[totalSamples];

        if (mode != SoundscapeMode.Tidinit)
        {
            var rng = new Random(2343);
            double b0 = 0, b1 = 0, b2 = 0, lp = 0;
            float waveGain = mode == SoundscapeMode.Waves ? 0.55f : 0.24f;
            for (int i = 0; i < totalSamples; i++)
            {
                double white = rng.NextDouble() * 2.0 - 1.0;
                b0 = 0.997 * b0 + white * 0.04;
                b1 = 0.985 * b1 + white * 0.07;
                b2 = 0.950 * b2 + white * 0.12;
                double pink = (b0 + b1 + b2) * 0.25;
                double swell = 0.55 + 0.45 * Math.Sin(2.0 * Math.PI * 3.0 * i / totalSamples);
                lp = lp * 0.92 + pink * 0.08;
                mix[i] += (float)(lp * waveGain * swell);
            }
        }

        if (mode == SoundscapeMode.Waves)
        {
            CrossfadeLoopEdges(mix, (int)(SampleRate * 0.4));
            return mix;
        }

        const double D3 = 146.83, A3 = 220.00, D4 = 293.66, Eq4 = 319.20;
        const double F4 = 349.23, G4 = 392.00, A4 = 440.00, C5 = 523.25;
        const double D5 = 587.33, F5 = 698.46, A5 = 880.00;
        const double s = 0.2667;

        void Pluck(double barStartSec, double offsetSec, double freq, double dur, double slideRatio, float amp)
        {
            int pos = (int)((barStartSec + offsetSec) * SampleRate);
            float[] buf = SynthesizeTidinitPluck(freq, dur, slideRatio, amp);
            MixAt(mix, buf, pos);
        }

        void Drum(double barStartSec, double offsetSec, string kind, float amp)
        {
            if (mode != SoundscapeMode.Azawan) return;
            int pos = (int)((barStartSec + offsetSec) * SampleRate);
            if (kind == "doum") AddTbalDoum(mix, pos, amp);
            else if (kind == "tak") AddTbalTak(mix, pos, amp);
            else AddTbalSak(mix, pos, amp);
        }

        for (int bar = 0; bar < barCount; bar++)
        {
            double t0 = bar * barSec;

            Drum(t0, 0 * s, "doum", 0.34f);
            Drum(t0, 2 * s, "sak", 0.16f);
            Drum(t0, 3 * s, "tak", 0.22f);
            Drum(t0, 5 * s, "sak", 0.15f);
            Drum(t0, 6 * s, "doum", 0.31f);
            Drum(t0, 8 * s, "tak", 0.22f);
            Drum(t0, 9 * s, "sak", 0.16f);
            Drum(t0, 10.5 * s, "tak", 0.20f);

            switch (bar)
            {
                case 0:
                    Pluck(t0, 0, D3, 2.5, 1.0, 0.24f);
                    Pluck(t0, 0.04, D4, 1.3, 1.0, 0.26f);
                    Pluck(t0, 2 * s, Eq4, 1.0, D4 / Eq4, 0.22f);
                    Pluck(t0, 3 * s, F4, 1.4, Eq4 / F4, 0.28f);
                    Pluck(t0, 6 * s, G4, 1.7, F4 / G4, 0.30f);
                    Pluck(t0, 7 * s, A4, 1.9, 1.0, 0.18f);
                    Pluck(t0, 9 * s, F4, 1.2, 1.0, 0.23f);
                    break;
                case 1:
                    Pluck(t0, 0, A3, 2.3, 1.0, 0.22f);
                    Pluck(t0, 0.02, A4, 1.5, G4 / A4, 0.28f);
                    Pluck(t0, 3 * s, C5, 1.4, A4 / C5, 0.28f);
                    Pluck(t0, 4.5 * s, D5, 1.8, 1.0, 0.20f);
                    Pluck(t0, 6 * s, A4, 1.4, 1.0, 0.26f);
                    Pluck(t0, 8 * s, G4, 1.2, F4 / G4, 0.23f);
                    Pluck(t0, 10 * s, F4, 1.3, 1.0, 0.23f);
                    break;
                case 2:
                    Pluck(t0, 0, D3, 2.6, 1.0, 0.25f);
                    Pluck(t0, 0.05, F5, 1.9, 1.0, 0.16f);
                    Pluck(t0, 1.5 * s, D5, 1.7, 1.0, 0.17f);
                    Pluck(t0, 3 * s, G4, 1.3, 1.0, 0.26f);
                    Pluck(t0, 5 * s, A4, 1.2, G4 / A4, 0.26f);
                    Pluck(t0, 6 * s, C5, 1.6, A4 / C5, 0.29f);
                    Pluck(t0, 9 * s, A4, 1.3, 1.0, 0.24f);
                    break;
                case 3:
                    Pluck(t0, 0, D3, 2.6, 1.0, 0.25f);
                    Pluck(t0, 0.03, G4, 1.2, 1.0, 0.25f);
                    Pluck(t0, 2 * s, F4, 1.2, 1.0, 0.26f);
                    Pluck(t0, 4.5 * s, Eq4, 1.3, F4 / Eq4, 0.24f);
                    Pluck(t0, 6 * s, D4, 2.0, Eq4 / D4, 0.30f);
                    Pluck(t0, 7.5 * s, A4, 1.8, 1.0, 0.17f);
                    Pluck(t0, 9 * s, D5, 1.9, 1.0, 0.19f);
                    break;
                case 4:
                    Pluck(t0, 0, D3, 2.2, 1.0, 0.26f);
                    Pluck(t0, 1.5 * s, A3, 1.3, 1.0, 0.20f);
                    Pluck(t0, 3 * s, D4, 1.4, 1.0, 0.28f);
                    Pluck(t0, 5 * s, F4, 1.1, 1.0, 0.25f);
                    Pluck(t0, 6 * s, G4, 1.6, F4 / G4, 0.29f);
                    Pluck(t0, 9 * s, A4, 1.5, G4 / A4, 0.28f);
                    Pluck(t0, 10.5 * s, F5, 1.6, 1.0, 0.16f);
                    break;
                case 5:
                    Pluck(t0, 0, A3, 2.4, 1.0, 0.22f);
                    Pluck(t0, 0.04, D5, 1.6, C5 / D5, 0.27f);
                    Pluck(t0, 3 * s, C5, 1.4, 1.0, 0.26f);
                    Pluck(t0, 4.5 * s, A5, 1.5, 1.0, 0.13f);
                    Pluck(t0, 6 * s, A4, 1.5, 1.0, 0.26f);
                    Pluck(t0, 9 * s, G4, 1.4, 1.0, 0.24f);
                    break;
                case 6:
                    Pluck(t0, 0, D3, 2.6, 1.0, 0.25f);
                    Pluck(t0, 0.02, F4, 1.2, 1.0, 0.25f);
                    Pluck(t0, 2 * s, G4, 1.2, F4 / G4, 0.27f);
                    Pluck(t0, 4 * s, A4, 1.3, G4 / A4, 0.28f);
                    Pluck(t0, 6 * s, C5, 1.5, A4 / C5, 0.29f);
                    Pluck(t0, 8.5 * s, D5, 1.7, C5 / D5, 0.29f);
                    Pluck(t0, 9.5 * s, F5, 1.8, 1.0, 0.18f);
                    break;
                default:
                    Pluck(t0, 0, D3, 2.8, 1.0, 0.26f);
                    Pluck(t0, 0.03, C5, 1.2, 1.0, 0.24f);
                    Pluck(t0, 2 * s, A4, 1.2, 1.0, 0.25f);
                    Pluck(t0, 4.5 * s, F4, 1.3, 1.0, 0.24f);
                    Pluck(t0, 6 * s, D4, 2.2, Eq4 / D4, 0.30f);
                    Pluck(t0, 6.5 * s, A4, 1.7, 1.0, 0.17f);
                    Pluck(t0, 8.5 * s, D5, 1.8, 1.0, 0.18f);
                    break;
            }
        }

        ApplySimpleKhaimaReverb(mix, 0.24, 0.26);
        CrossfadeLoopEdges(mix, (int)(SampleRate * 0.25));
        return mix;
    }

    private static float[] SynthesizeTidinitPluck(double targetFreq, double durationSec, double slideStartRatio, double amplitude)
    {
        int totalSamples = Math.Max(64, (int)(SampleRate * durationSec));
        var output = new float[totalSamples];

        double basePeriod = SampleRate / Math.Max(65.0, targetFreq);
        int period = Math.Max(4, (int)Math.Round(basePeriod));
        var ring = new float[period];
        var rng = new Random((int)(targetFreq * 100));

        double lp = 0;
        for (int i = 0; i < period; i++)
        {
            double white = rng.NextDouble() * 2.0 - 1.0;
            lp = lp * 0.45 + white * 0.55;
            ring[i] = (float)(lp * 0.68 + Math.Sin(2.0 * Math.PI * i / period) * 0.35);
        }

        var raw = new float[totalSamples + 64];
        const float brightness = 0.485f;
        const float damping = 0.9938f;
        int idx = 0;
        for (int s = 0; s < raw.Length; s++)
        {
            int next = (idx + 1) % period;
            float filtered = damping * (brightness * ring[idx] + (1.0f - brightness) * ring[next]);
            ring[idx] = filtered;
            raw[s] = filtered;
            idx = next;
        }

        double readPos = 0.0;
        int glideSamples = (int)(SampleRate * 0.095);
        int fadeTail = Math.Min(900, totalSamples / 4);

        for (int s = 0; s < totalSamples; s++)
        {
            double rate = 1.0;
            if (Math.Abs(slideStartRatio - 1.0) > 0.002 && s < glideSamples)
            {
                double t = (double)s / glideSamples;
                rate = slideStartRatio + (1.0 - slideStartRatio) * t;
            }

            int i0 = Math.Min(raw.Length - 2, (int)readPos);
            double frac = readPos - i0;
            double sample = raw[i0] * (1.0 - frac) + raw[i0 + 1] * frac;
            double env = s > totalSamples - fadeTail ? (double)(totalSamples - s) / fadeTail : 1.0;
            output[s] = (float)(sample * amplitude * env);
            readPos += rate;
            if (readPos >= raw.Length - 2) break;
        }

        return output;
    }

    private static void AddTbalDoum(float[] target, int startSample, float amp)
    {
        int len = (int)(SampleRate * 0.38);
        double phase = 0;
        for (int i = 0; i < len && startSample + i < target.Length; i++)
        {
            double t = (double)i / SampleRate;
            double freq = 49.0 + (125.0 - 49.0) * Math.Exp(-t * 14.0);
            phase += 2.0 * Math.PI * freq / SampleRate;
            double env = Math.Min(1.0, t / 0.008) * Math.Exp(-t * 8.5);
            target[startSample + i] += (float)(Math.Sin(phase) * env * amp);
        }
    }

    private static void AddTbalTak(float[] target, int startSample, float amp)
    {
        int len = (int)(SampleRate * 0.16);
        double phase = 0;
        var rng = new Random(911);
        for (int i = 0; i < len && startSample + i < target.Length; i++)
        {
            double t = (double)i / SampleRate;
            double freq = 158.0 + (335.0 - 158.0) * Math.Exp(-t * 28.0);
            phase += 2.0 * Math.PI * freq / SampleRate;
            double tri = 2.0 * Math.Abs(2.0 * (phase / (2.0 * Math.PI) - Math.Floor(phase / (2.0 * Math.PI) + 0.5))) - 1.0;
            double snap = (rng.NextDouble() * 2.0 - 1.0) * Math.Exp(-t * 48.0) * 0.35;
            double env = Math.Min(1.0, t / 0.004) * Math.Exp(-t * 22.0);
            target[startSample + i] += (float)((tri * 0.78 + snap) * env * amp);
        }
    }

    private static void AddTbalSak(float[] target, int startSample, float amp)
    {
        int len = (int)(SampleRate * 0.06);
        var rng = new Random(404);
        double lp = 0;
        for (int i = 0; i < len && startSample + i < target.Length; i++)
        {
            double t = (double)i / SampleRate;
            double white = rng.NextDouble() * 2.0 - 1.0;
            lp = lp * 0.6 + white * 0.4;
            double env = (1.0 - (double)i / len) * Math.Exp(-t * 26.0);
            target[startSample + i] += (float)(lp * env * amp);
        }
    }

    private static void MixAt(float[] dst, float[] src, int offset)
    {
        for (int i = 0; i < src.Length; i++)
        {
            int pos = offset + i;
            if (pos >= 0 && pos < dst.Length)
            {
                dst[pos] += src[i];
            }
        }
    }

    private static void ApplySimpleKhaimaReverb(float[] samples, double delaySec, double wet)
    {
        int d = Math.Max(1, (int)(SampleRate * delaySec));
        double lp = 0;
        for (int i = d; i < samples.Length; i++)
        {
            lp = lp * 0.55 + samples[i - d] * 0.45;
            samples[i] += (float)(lp * wet);
        }
    }

    private static void CrossfadeLoopEdges(float[] samples, int fadeLen)
    {
        if (samples.Length < fadeLen * 2) return;
        for (int i = 0; i < fadeLen; i++)
        {
            float w = (float)i / fadeLen;
            int tailIdx = samples.Length - fadeLen + i;
            float blended = samples[i] * w + samples[tailIdx] * (1f - w);
            samples[i] = blended;
            samples[tailIdx] *= (1f - w);
        }
    }

    private static byte[] EncodePcm16Wav(float[] samples, double volume)
    {
        int dataBytes = samples.Length * 2;
        using var ms = new MemoryStream(44 + dataBytes);
        using var bw = new BinaryWriter(ms);

        bw.Write("RIFF"u8);
        bw.Write(36 + dataBytes);
        bw.Write("WAVE"u8);
        bw.Write("fmt "u8);
        bw.Write(16);
        bw.Write((short)1);
        bw.Write((short)1);
        bw.Write(SampleRate);
        bw.Write(SampleRate * 2);
        bw.Write((short)2);
        bw.Write((short)16);
        bw.Write("data"u8);
        bw.Write(dataBytes);

        for (int i = 0; i < samples.Length; i++)
        {
            double s = Math.Tanh(samples[i] * volume);
            short pcm = (short)Math.Clamp((int)(s * 32000.0), short.MinValue, short.MaxValue);
            bw.Write(pcm);
        }

        bw.Flush();
        return ms.ToArray();
    }

    public void Dispose()
    {
        StopMusic();
        lock (_sync)
        {
            try
            {
                _sfxPlayer?.Stop();
                _sfxPlayer?.Dispose();
                _sfxStream?.Dispose();
            }
            catch
            {
                // Ignorer
            }
        }
    }
}
