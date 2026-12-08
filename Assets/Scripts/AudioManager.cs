using System.Collections.Generic;
using UnityEngine;

public enum Sfx
{
    PaddleHit,
    WallHit,
    BrickHit,
    BrickBreak,
    PowerUp,
    ExtraLife,
    LifeLost,
    Launch,
    LevelComplete,
    GameOver,
    Click,
}

/// <summary>
/// Reprodueix els efectes sonors. Es crea sol la primera vegada que es fa servir
/// i sobreviu als canvis d'escena.
///
/// Per defecte els sons es generen per codi (ones senzilles estil arcade). Si es vol fer servir
/// un àudio propi, n'hi ha prou de posar un clip a Assets/Resources/Sounds amb el nom del so
/// (per exemple "BrickBreak.wav") i tindrà prioritat sobre el sintetitzat.
/// </summary>
public class AudioManager : MonoBehaviour
{
    private const int SampleRate = 44100;
    private const float MasterVolume = 0.6f;

    private enum Wave { Square, Triangle, Noise }

    private static AudioManager instance;

    private readonly Dictionary<Sfx, AudioClip> clips = new Dictionary<Sfx, AudioClip>();
    private readonly Dictionary<Sfx, float> volumes = new Dictionary<Sfx, float>();
    private AudioSource source;

    public static void Play(Sfx sfx)
    {
        if (!Application.isPlaying) return;

        if (instance == null)
        {
            GameObject go = new GameObject("AudioManager");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<AudioManager>();
        }
        instance.PlayClip(sfx);
    }

    private void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;

        // Volums relatius: els sons que es repeteixen molt (rebots) són més suaus.
        Register(Sfx.PaddleHit, 0.35f, Tone(0.07f, 440f, 520f, Wave.Square));
        Register(Sfx.WallHit, 0.2f, Tone(0.05f, 300f, 300f, Wave.Triangle));
        Register(Sfx.BrickHit, 0.3f, Tone(0.06f, 700f, 600f, Wave.Square));
        Register(Sfx.BrickBreak, 0.35f, Mix(Tone(0.12f, 900f, 300f, Wave.Square), Tone(0.12f, 0f, 0f, Wave.Noise), 0.3f));
        Register(Sfx.PowerUp, 0.4f, Notes(0.07f, Wave.Square, 523f, 659f, 784f, 1047f));
        Register(Sfx.ExtraLife, 0.45f, Notes(0.09f, Wave.Triangle, 784f, 988f, 1175f, 1568f));
        Register(Sfx.LifeLost, 0.5f, Tone(0.6f, 500f, 80f, Wave.Triangle));
        Register(Sfx.Launch, 0.3f, Tone(0.12f, 300f, 700f, Wave.Triangle));
        Register(Sfx.LevelComplete, 0.45f, Notes(0.12f, Wave.Square, 523f, 659f, 784f, 659f, 784f, 1047f));
        Register(Sfx.GameOver, 0.5f, Notes(0.25f, Wave.Triangle, 392f, 330f, 262f, 196f));
        Register(Sfx.Click, 0.3f, Tone(0.04f, 1000f, 1000f, Wave.Square));
    }

    private void PlayClip(Sfx sfx)
    {
        if (clips.TryGetValue(sfx, out AudioClip clip))
        {
            source.PlayOneShot(clip, volumes[sfx] * MasterVolume);
        }
    }

    private void Register(Sfx sfx, float volume, float[] synthesized)
    {
        AudioClip custom = Resources.Load<AudioClip>("Sounds/" + sfx);
        if (custom == null)
        {
            custom = AudioClip.Create(sfx.ToString(), synthesized.Length, 1, SampleRate, false);
            custom.SetData(synthesized, 0);
        }
        clips[sfx] = custom;
        volumes[sfx] = volume;
    }

    /// <summary>To amb freqüència que llisca de startHz a endHz i una envolvent que s'apaga.</summary>
    private static float[] Tone(float duration, float startHz, float endHz, Wave wave)
    {
        int length = Mathf.CeilToInt(duration * SampleRate);
        float[] data = new float[length];
        float phase = 0f;

        for (int i = 0; i < length; i++)
        {
            float t = (float)i / length;
            float frequency = Mathf.Lerp(startHz, endHz, t);
            phase += frequency / SampleRate;

            float sample;
            switch (wave)
            {
                case Wave.Square: sample = (phase % 1f) < 0.5f ? 1f : -1f; break;
                case Wave.Triangle: sample = 1f - 4f * Mathf.Abs((phase % 1f) - 0.5f); break;
                default: sample = Random.Range(-1f, 1f); break;
            }

            float attack = Mathf.Clamp01(i / (SampleRate * 0.004f)); // evita "clics"
            float release = 1f - t;
            data[i] = sample * attack * release * release;
        }
        return data;
    }

    private static float[] Notes(float noteDuration, Wave wave, params float[] frequencies)
    {
        List<float> data = new List<float>();
        foreach (float frequency in frequencies) data.AddRange(Tone(noteDuration, frequency, frequency, wave));
        return data.ToArray();
    }

    private static float[] Mix(float[] a, float[] b, float bVolume)
    {
        float[] result = new float[Mathf.Max(a.Length, b.Length)];
        for (int i = 0; i < result.Length; i++)
        {
            float sa = i < a.Length ? a[i] : 0f;
            float sb = i < b.Length ? b[i] : 0f;
            result[i] = Mathf.Clamp(sa + sb * bVolume, -1f, 1f);
        }
        return result;
    }
}
