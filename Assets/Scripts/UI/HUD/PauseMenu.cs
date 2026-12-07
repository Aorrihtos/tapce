using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    #region Params
    [Header("UI References")]
    [Space(10)]
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private TMP_Text _muteButtonText;
    #endregion

    private bool _muted;

    private void Start()
    {
        pauseMenu.SetActive(false);
        _muted = AudioManager.Instance != null && AudioManager.Instance.IsMuted;
        SetMuteButtonText();
    }

    public void PauseGame()
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }

    public void ExitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartScreen");
    }

    public void MuteOrUnmute()
    {
        _muted = !_muted;

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMuted(_muted);
        }

        SetMuteButtonText();
    }

    private void SetMuteButtonText()
    {
        string text = _muted ? "UNMUTE" : "MUTE";
        _muteButtonText.SetText(text);
    }
}
