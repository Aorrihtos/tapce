using System;
using UnityEngine;

[CreateAssetMenu(fileName = "BonusConfig", menuName = "Scriptable Objects/Gameplay/Bonus Config")]
public class BonusConfig : ScriptableObject
{
    [Serializable]
    internal struct BonusLevelData
    {
        #region Params
        [Header("Level settings")]
        [Space(10)]
        [SerializeField, Min(1)] private int pointsRequired;
        [SerializeField, Min(0f)] private float duration;
        #endregion

        public int PointsRequired => pointsRequired;
        public float Duration => duration;
    }

    #region Params
    [Header("Bonus Levels")]
    [Space(10)]
    [Tooltip("Element 0 is level x1, element 1 is level x2, and so on.")]
    [SerializeField] private BonusLevelData[] levels = Array.Empty<BonusLevelData>();
    #endregion

    internal int LevelCount => levels.Length;

    internal BonusLevelData GetLevel(int level)
    {
        if (level < 1 || level > LevelCount)
            throw new ArgumentOutOfRangeException(nameof(level), level, "Bonus level is not configured.");

        return levels[level - 1];
    }
}
