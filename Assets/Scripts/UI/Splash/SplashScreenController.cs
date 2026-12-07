using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashScreenController : MonoBehaviour
{

    #region Params
    [Header("Fade animation")]
    [Space(10)]
    public Animator fadeAnimator;
    #endregion

    public void ChangeScene()
    {
        StartCoroutine(ChangeWithFade());
    }

    IEnumerator ChangeWithFade()
    {
        fadeAnimator.SetTrigger(AnimatorParams.fadeOut);
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene("StartScreen");
    }
}
