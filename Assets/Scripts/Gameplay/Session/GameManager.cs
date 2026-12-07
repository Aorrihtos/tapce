using UnityEngine;
using UnityEngine.SceneManagement;

//Manages game states
[RequireComponent(typeof(GameHudController))]
[RequireComponent(typeof(GameAudioController))]
public class GameManager : MonoBehaviour
{
    #region Params
    [Header("Bonus Configuration")]
    [Space(10)]
    [SerializeField] private BonusConfig bonusConfig;
    #endregion

    #region Runtime references
    private GameHudController gameHudController;
    private GameAudioController gameAudioController;
    #endregion

    public GameSession Session { get; private set; }

    private void Awake()
    {
        gameHudController = GetComponent<GameHudController>();
        gameAudioController = GetComponent<GameAudioController>();

        Session = new GameSession(bonusConfig);
        gameHudController.Initialize(Session);
        gameAudioController.Initialize(Session);
    }

    private void Update()
    {
        Session.UpdateBonus(Time.deltaTime);
    }

    public void SetBonusLevel(int level)
    {
        Session.SetBonusLevel(level);
    }

    public void ResetBonus()
    {
        Session.ResetBonus();
    }

    public bool LoseLife()
    {
        bool hasLivesRemaining = Session.LoseLife();
        if (!hasLivesRemaining)
        {
            PlayerPrefs.SetInt("lastScore", Session.Score);
            SceneManager.LoadScene("ScoreScene");
        }

        return hasLivesRemaining;
    }

    //Get points froms sessions and show it in the hud
    public void AddPoints(int reward, Vector3 position)
    {
        int awardedPoints = Session.AddPoints(reward);
        gameHudController.ShowFloatingPoints(awardedPoints, position);
    }

    #region Validation
    private void OnValidate()
    {
        if (bonusConfig == null)
            Debug.LogError("Assign the bonus configuration asset in the Bonus Config field.", this);
    }
    #endregion
}
