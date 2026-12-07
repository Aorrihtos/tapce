using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ConfirmPlayerID : MonoBehaviour
{

    #region Params
    [Header("Player ID letters")]
    [Space(10)]
    [SerializeField] private TMP_Text _firstLetter;
    [SerializeField] private TMP_Text _secondLetter;
    [SerializeField] private TMP_Text _thirdLetter;
    #endregion

    public void ConfirmIDAndStart()
    {
        // Get the ID and store it
        string currentID = _firstLetter.text + _secondLetter.text + _thirdLetter.text;
        PlayerPrefs.SetString("playerID", currentID);

        // Start the game
        SceneManager.LoadScene("TestScene");
    }
}
