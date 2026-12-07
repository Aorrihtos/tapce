using TMPro;
using UnityEngine;

public class PointCounterController : MonoBehaviour
{

    #region Params
    [Header("Score display")]
    [Space(10)]
    [SerializeField] private TMP_Text _counterUI;
    [SerializeField] private TMP_Text _bonusUI;
    #endregion
    private int _points;

    void Awake()
    {
        _counterUI.SetText(_points.ToString().PadLeft(4, '0'));
    }

    public void AddPoints(int reward)
    {
        _points += reward;
        _counterUI.SetText(_points.ToString().PadLeft(4, '0'));
    }

    public void SetPoints(int points)
    {
        _points = points;
        _counterUI.SetText(_points.ToString().PadLeft(4, '0'));
    }

    public void ResetPoints()
    {
        _points = 0;
        _counterUI.SetText(_points.ToString().PadLeft(4, '0'));
    }

    public int GetPoints()
    {
        return _points;
    }

    public void SetBonusLevel(int bonusLevel)
    {
        _bonusUI.SetText("x" + bonusLevel.ToString());
    }
}
