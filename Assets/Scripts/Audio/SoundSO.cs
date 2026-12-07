using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "New Sound", menuName = "Scriptable Objects/Audio/Sound")]
public class SoundSO : ScriptableObject
{
    #region Params
    [Header("Audio Clips")]
    [Space(10)]
    [SerializeField] private AudioClip[] audioClips;

    [Header("Sound Settings")]
    [Space(10)]
    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;
    [SerializeField] private Vector2 pitchRange = Vector2.one;
    [SerializeField] private AudioMixerGroup mixerGroup;
    #endregion

    public float Volume => volume;
    public AudioMixerGroup MixerGroup => mixerGroup;

    public AudioClip GetRandomClip()
    {
        if (audioClips == null || audioClips.Length == 0)
            return null;

        return audioClips[Random.Range(0, audioClips.Length)];
    }

    public float GetRandomPitch()
    {
        return Random.Range(pitchRange.x, pitchRange.y);
    }
}
