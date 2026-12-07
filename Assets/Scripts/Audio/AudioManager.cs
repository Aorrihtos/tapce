using UnityEngine;

public class AudioManager : PersistentSingleton<AudioManager>
{
    #region Params
    [Header("Audio Sources")]
    [Space(10)]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    #endregion

    public bool IsMuted { get; private set; }

    public void PlayMusic(SoundSO sound)
    {
        if (sound == null) return;

        AudioClip clip = sound.GetRandomClip();
        if (clip == null) return;

        musicSource.outputAudioMixerGroup = sound.MixerGroup;
        musicSource.volume = sound.Volume;
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void PlaySFX(SoundSO sound)
    {
        if (sound == null) return;

        AudioClip clip = sound.GetRandomClip();
        if (clip == null) return;

        sfxSource.outputAudioMixerGroup = sound.MixerGroup;
        sfxSource.pitch = sound.GetRandomPitch();
        sfxSource.PlayOneShot(clip, sound.Volume);
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void SetMuted(bool isMuted)
    {
        musicSource.mute = isMuted;
        sfxSource.mute = isMuted;
        IsMuted = isMuted;
    }
}
