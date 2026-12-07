using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(MenuHudController))]
[RequireComponent(typeof(MenuAudioController))]
public class MenuManager : MonoBehaviour
{
    #region Params
    [Header("Transition")]
    [Space(10)]
    [SerializeField] private float transitionTime = 1f;
    #endregion

    #region Runtime references
    private MenuHudController menuHudController;
    private MenuAudioController menuAudioController;
    #endregion

    private void Awake()
    {
        menuHudController = GetComponent<MenuHudController>();
        menuAudioController = GetComponent<MenuAudioController>();
    }

    public void LoadNextScene(InputAction.CallbackContext callbackContext)
    {
        if (!callbackContext.performed || !SplashScreen.isFinished)
            return;

        StartCoroutine(LoadLevel("SetIdentifierScene"));
    }

    private IEnumerator LoadLevel(string scene)
    {
        menuHudController.PlayStartTransition();
        menuAudioController.PlayStartSound();

        yield return new WaitForSeconds(transitionTime);

        SceneManager.LoadScene(scene);
    }
}
