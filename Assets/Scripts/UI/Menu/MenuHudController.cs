using UnityEngine;

public class MenuHudController : MonoBehaviour
{
    #region Params
    [Header("UI References")]
    [Space(10)]
    [SerializeField] private Animator startTextAnimator;
    #endregion

    public void PlayStartTransition()
    {
        startTextAnimator.SetTrigger(AnimatorParams.started);
    }
}
