using TMPro;
using UnityEngine;
using UnityEngine.UI;

//Manages game UI
public class GameHudController : MonoBehaviour
{
    #region Params
    [Header("Score References")]
    [Space(10)]
    [SerializeField] private PointCounterController _pointCounter;
    [SerializeField] private GameObject floatingPoints;

    [Header("Lives References")]
    [Space(10)]
    [SerializeField] private Transform livesContainer;

    [Header("Bonus References")]
    [Space(10)]
    [SerializeField] private Animator _bonusAnimator;
    [SerializeField] private Slider _bonusSlider;
    [SerializeField] private GameObject _bonusTextObject;
    #endregion

    #region Runtime references
    private GameSession session;
    private Animator bonusTextAnimator;
    private TMP_Text bonusText;
    #endregion

    public void Initialize(GameSession gameSession)
    {
        session = gameSession;

        if (_bonusTextObject)
        {
            bonusTextAnimator = _bonusTextObject.GetComponent<Animator>();
            bonusText = _bonusTextObject.GetComponent<TMP_Text>();
        }

        //EVENT SUBS
        session.ScoreChanged += HandleScoreChanged;
        session.LivesChanged += HandleLivesChanged;
        session.BonusLevelChanged += HandleBonusLevelChanged;
        session.BonusTimeChanged += HandleBonusTimeChanged;
        session.BonusLost += HandleBonusLost;

        _pointCounter.SetPoints(session.Score);
        _pointCounter.SetBonusLevel(session.CurrentBonusLevel);
        HandleLivesChanged(session.Lives);
    }

    private void OnDestroy()
    {
        if (session == null) return;

        session.ScoreChanged -= HandleScoreChanged;
        session.LivesChanged -= HandleLivesChanged;
        session.BonusLevelChanged -= HandleBonusLevelChanged;
        session.BonusTimeChanged -= HandleBonusTimeChanged;
        session.BonusLost -= HandleBonusLost;
    }

    public void ShowFloatingPoints(int awardedPoints, Vector3 position)
    {
        floatingPoints.GetComponentInChildren<TextMesh>().text = "+" + awardedPoints;
        Instantiate(floatingPoints, position, Quaternion.identity);
    }

    private void HandleScoreChanged(int score)
    {
        _pointCounter.SetPoints(score);
    }

    private void HandleLivesChanged(int lives)
    {
        if (livesContainer == null)
            return;

        for (int i = 0; i < livesContainer.childCount; i++)
        {
            livesContainer.GetChild(i).gameObject.SetActive(i < lives);
        }
    }

    //Change bonus level
    private void HandleBonusLevelChanged(int level, float timeout)
    {
        _pointCounter.SetBonusLevel(level);

        //Bonus slider
        _bonusSlider.maxValue = timeout;
        _bonusSlider.value = timeout;

        //Bonus animations
        _bonusAnimator.SetTrigger(AnimatorParams.updateBonus);
        bonusText.text = "BONUS \n X" + level;
        bonusTextAnimator.SetTrigger(AnimatorParams.blink);
    }

    private void HandleBonusTimeChanged(float remainingTime)
    {
        _bonusSlider.value = remainingTime;
    }

    //Lose bonus
    private void HandleBonusLost()
    {
        _pointCounter.SetBonusLevel(session.CurrentBonusLevel);
        _bonusAnimator.SetTrigger(AnimatorParams.updateBonus);

        bonusText.text = "BONUS LOST";
        bonusTextAnimator.SetTrigger(AnimatorParams.blink);
    }

    #region Validation
    private void OnValidate()
    {
        if (livesContainer == null)
            Debug.LogWarning("Assign Lives Container to display the remaining lives.", this);
    }
    #endregion
}
