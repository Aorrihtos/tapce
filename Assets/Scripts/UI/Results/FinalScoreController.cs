
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// Manages the final screen UI 
/// </summary>
public class FinalScoreController : MonoBehaviour
{
    #region Params
    [Header("Score titles")]
    [Space(10)]
    [SerializeField] private GameObject _scoreRankTitle;
    [SerializeField] private GameObject _scoreErrorTitle;

    [Header("Status panels")]
    [Space(10)]
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private GameObject _errorPanel;

    [Header("Ranking rows")]
    [Space(10)]
    [SerializeField] private TMP_Text[] _rankRows = System.Array.Empty<TMP_Text>();
    #endregion

    #region Runtime references
    private readonly RankingClient _rankingClient = new RankingClient();
    private TMP_Text _scoreTitleText;
    private TMP_Text _scoreErrorText;
    #endregion

    #region Runtime state
    private bool _canContinue = false;
    private int _finalScore = 0000;
    private string _username = "AAA";
    #endregion

    void Awake()
    {
        // Set the title of score
        _finalScore = PlayerPrefs.GetInt("lastScore");
        _username = PlayerPrefs.GetString("playerID");

        // Set score text for both error and rank panels
        _scoreTitleText = _scoreRankTitle.GetComponent<TMP_Text>();
        _scoreErrorText = _scoreErrorTitle.GetComponent<TMP_Text>();
        _scoreTitleText.SetText(_scoreTitleText.text + _finalScore.ToString().PadLeft(4, '0'));
        _scoreErrorText.SetText(_scoreErrorText.text + _finalScore.ToString().PadLeft(4, '0'));

        _errorPanel.SetActive(false);
    }

    void Start()
    {
        StartCoroutine(_rankingClient.PostScore(_username, _finalScore, HandleScorePosted));
    }

    private void Update()
    {
        if (_loadingPanel.activeSelf || _canContinue) return;
        StartCoroutine(EnableCanContinue());
    }

    private IEnumerator EnableCanContinue()
    {
        yield return new WaitForSeconds(1);
        _canContinue = true;
    }

    private void HandleScorePosted(string error)
    {
        if (error != null)
        {
            Debug.Log("Se ha producido un error: " + error);
            _errorPanel.SetActive(true);
            _loadingPanel.SetActive(false);
            return;
        }

        Debug.Log("Se ha guardado OK");
        StartCoroutine(_rankingClient.GetRank(HandleRankReceived));
    }

    private void HandleRankReceived(List<RankData> rankData, string error)
    {
        if (error == null)
            SetRankTableData(rankData);
        else
            _errorPanel.SetActive(true);

        _loadingPanel.SetActive(false);
    }

    private void SetRankTableData(List<RankData> rankData)
    {
        int entryCount = rankData?.Count ?? 0;

        for (int i = 0; i < _rankRows.Length; i++)
        {
            TMP_Text row = _rankRows[i];
            if (row == null)
                continue;

            RankData entry = i < entryCount ? rankData[i] : null;
            row.SetText(entry == null ? string.Empty : entry.username + "  " + entry.score);
        }
    }


    public void RetryGame(InputAction.CallbackContext callbackContext)
    {
        if (callbackContext.performed && _canContinue)
        {
            SceneManager.LoadScene("StartScreen");
        }
    }

    #region Validation
    private void OnValidate()
    {
        if (_rankRows == null || _rankRows.Length == 0)
        {
            Debug.LogWarning("Assign the text components in Ranking Rows to display the leaderboard.", this);
            return;
        }

        for (int i = 0; i < _rankRows.Length; i++)
        {
            if (_rankRows[i] == null)
                Debug.LogWarning($"Ranking Rows: row {i + 1} is not assigned.", this);
        }
    }
    #endregion
}
