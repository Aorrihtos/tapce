using System.Collections;
using UnityEngine;

public class MenuIdleAnimation : MonoBehaviour
{

    #region Params
    [Header("Animation references")]
    [Space(10)]
    [SerializeField] private GameObject armRight;
    #endregion

    private Animator animator;


    void Awake()
    {
        animator = gameObject.GetComponent<Animator>();
    }

    void Start()
    {
        StartCoroutine(ManageAnimationLoop());
    }

    void DeactivateArm()
    {
        var animate = armRight.gameObject.GetComponent<Animator>();
        if (animate.enabled)
        {
            animate.enabled = false;
        }
        armRight.SetActive(false);
    }

    void ActivateArm()
    {
        armRight.SetActive(true);
    }

    void SetBlinkAnimationFalse()
    {
        animator.SetBool(AnimatorParams.menuTapceBlinks, false);
    }

    void SetIdleAnimationFalse()
    {
        animator.SetBool(AnimatorParams.menuTapceIdle, false);
    }

    IEnumerator ManageAnimationLoop()
    {
        int animationParam = AnimatorParams.menuTapceIdle;

        while (true)
        {
            var rnd = new System.Random();

            switch (rnd.Next(2))
            {
                case 0:
                    animationParam = AnimatorParams.menuTapceBlinks;
                    break;
                case 1:
                    animationParam = AnimatorParams.menuTapceIdle;
                    break;
            }

            yield return new WaitForSeconds(3f);
            animator.SetBool(animationParam, true);
        }

    }

}
