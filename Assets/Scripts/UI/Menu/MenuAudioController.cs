using UnityEngine;

public class MenuAudioController : MonoBehaviour
{
    #region Params
    [Header("Audio")]
    [Space(10)]
    [SerializeField] private SoundSO menuMusic;
    [SerializeField] private SoundSO pressStartSound;
    #endregion

    private void Start()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(menuMusic);
        }
    }

    public void PlayStartSound()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(pressStartSound);
        }
    }

    #region Validation
    private void OnValidate()
    {
        if (menuMusic == null)
            Debug.LogWarning("Assign Menu Music to play music on the main menu.", this);
    }
    #endregion
}
