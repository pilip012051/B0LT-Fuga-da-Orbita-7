using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Gerenciador de áudio persistente: uma fonte para música (em loop) e uma para efeitos.
/// Os clipes ficam em Assets/Resources/Audio e são carregados por nome sob demanda.
/// </summary>
public class AudioManager : MonoBehaviour
{
    static AudioManager instance;
    AudioSource music;
    AudioSource sfx;
    readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
    string currentMusic;
    public static bool Muted { get; private set; }

    public const float MusicVolume = 0.45f;
    public const float SfxVolume = 0.8f;

    static AudioManager Instance
    {
        get
        {
            if (instance == null)
            {
                var go = new GameObject("AudioManager");
                DontDestroyOnLoad(go);
                instance = go.AddComponent<AudioManager>();
                instance.music = go.AddComponent<AudioSource>();
                instance.music.loop = true;
                instance.music.playOnAwake = false;
                instance.music.volume = MusicVolume;
                instance.sfx = go.AddComponent<AudioSource>();
                instance.sfx.playOnAwake = false;
                instance.sfx.volume = SfxVolume;
            }
            return instance;
        }
    }

    AudioClip Get(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;
        if (!cache.TryGetValue(name, out var clip))
        {
            clip = Resources.Load<AudioClip>("Audio/" + name);
            cache[name] = clip;
        }
        return clip;
    }

    /// <summary>Toca um efeito sonoro com leve variação de tom para não soar repetitivo.</summary>
    public static void Play(string name, float volume = 1f, float pitchJitter = 0.05f)
    {
        var a = Instance;
        var clip = a.Get(name);
        if (clip == null) return;
        a.sfx.pitch = 1f + Random.Range(-pitchJitter, pitchJitter);
        a.sfx.PlayOneShot(clip, volume);
    }

    public static void PlayMusic(string name)
    {
        var a = Instance;
        if (a.currentMusic == name && a.music.isPlaying) return;
        var clip = a.Get(name);
        a.currentMusic = name;
        a.music.clip = clip;
        if (clip != null) a.music.Play();
    }

    public static void StopMusic()
    {
        Instance.music.Stop();
        Instance.currentMusic = null;
    }

    public static void ToggleMute()
    {
        Muted = !Muted;
        AudioListener.volume = Muted ? 0f : 1f;
    }
}
