using UnityEngine;

public class GameAudioController : MonoBehaviour
{
    #region Params
    [Header("Music")]
    [Space(10)]
    [SerializeField] private SoundSO gameplayMusic;

    [Header("Bonus Sounds")]
    [Space(10)]
    [SerializeField] private SoundSO bonusIncreasedSound;
    [SerializeField] private SoundSO bonusLostSound;
    #endregion

    private GameSession session;

    public void Initialize(GameSession gameSession)
    {
        session = gameSession;
        session.BonusLevelChanged += HandleBonusLevelChanged;
        session.BonusLost += HandleBonusLost;
    }

    private void Start()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(gameplayMusic);
        }
    }

    private void OnDestroy()
    {
        if (session == null) return;

        session.BonusLevelChanged -= HandleBonusLevelChanged;
        session.BonusLost -= HandleBonusLost;
    }

    //Event, called when bonus level changes
    private void HandleBonusLevelChanged(int level, float timeout)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(bonusIncreasedSound);
        }
    }

    //Event, called when bonus is lost
    private void HandleBonusLost()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(bonusLostSound);
        }
    }

    #region Validation
    private void OnValidate()
    {
        if (gameplayMusic == null)
            Debug.LogWarning("Assign Gameplay Music to play music during the game.", this);
    }
    #endregion
}
