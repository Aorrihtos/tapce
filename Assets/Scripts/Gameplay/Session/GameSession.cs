using System;

//Manage session points and bonus
public class GameSession
{
    private const int InitialLives = 3;

    private readonly BonusConfig bonusConfig;
    private int accumulatedPoints;

    public int Score { get; private set; }
    public int Lives { get; private set; } = InitialLives;
    public int CurrentBonusLevel { get; private set; } = 1;
    public float ActiveTimeout { get; private set; }

    public event Action<int> ScoreChanged;
    public event Action<int> LivesChanged;
    public event Action<int, float> BonusLevelChanged;
    public event Action<float> BonusTimeChanged;
    public event Action BonusLost;

    public GameSession(BonusConfig bonusConfig)
    {
        if (bonusConfig == null)
            throw new ArgumentNullException(nameof(bonusConfig));

        if (bonusConfig.LevelCount == 0)
            throw new ArgumentException("At least one bonus level must be configured.", nameof(bonusConfig));

        this.bonusConfig = bonusConfig;
    }

    //Manage bonus timer
    public void UpdateBonus(float deltaTime)
    {
        //Don't enter if there's no time left
        if (ActiveTimeout <= 0f)
            return;

        ActiveTimeout -= deltaTime; //Update time

        //Invoke event if the player has reached a bonus level
        if (CurrentBonusLevel > 1)
            BonusTimeChanged?.Invoke(ActiveTimeout);

        // If player has lost bonus
        if (ActiveTimeout <= 0f)
        {
            if (CurrentBonusLevel > 1)
                ResetBonus(); //Reset Bonus if they had reached one
            else
                accumulatedPoints = 0; //Reset points

            return;
        }


        var bonusData = bonusConfig.GetLevel(CurrentBonusLevel);

        //If they reach the goal points, upgrade bonus 
        if (accumulatedPoints < bonusData.PointsRequired)
            return;

        int nextLevel = Math.Min(CurrentBonusLevel + 1, bonusConfig.LevelCount);
        SetBonusLevel(nextLevel);
    }

    //Handle Bonus Level
    public void SetBonusLevel(int level)
    {
        var currentBonusData = bonusConfig.GetLevel(level);
        CurrentBonusLevel = level;
        accumulatedPoints = 0;

        //Set time for this bonus level
        if (currentBonusData.Duration > 0f)
        {
            ActiveTimeout = currentBonusData.Duration;
        }

        BonusLevelChanged?.Invoke(CurrentBonusLevel, ActiveTimeout); //Invoke bonus level changed event
    }

    public void ResetBonus()
    {
        CurrentBonusLevel = 1;
        accumulatedPoints = 0;
        BonusLost?.Invoke();
    }

    //Manage points addition
    public int AddPoints(int reward)
    {
        int awardedPoints = reward * CurrentBonusLevel; //Calculate points regarding bonus

        Score += awardedPoints;
        accumulatedPoints += awardedPoints;
        ScoreChanged?.Invoke(Score);

        //Add a seconds to the bonus timer, if there's a bonus
        if (ActiveTimeout > 0f)
        {
            ActiveTimeout += Math.Min(reward / 100, 1f);
        }
        else if (CurrentBonusLevel == 1)
        {
            ActiveTimeout = bonusConfig.GetLevel(1).Duration; //Reset bonus timer
        }

        return awardedPoints; //return final points
    }

    public bool LoseLife()
    {
        if (Lives <= 0)
            return false;

        Lives--;
        LivesChanged?.Invoke(Lives);

        return Lives > 0;
    }

}
