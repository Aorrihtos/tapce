using UnityEngine;

public static class AnimatorParams
{
    #region General
    public static readonly int blink = Animator.StringToHash("Blink");
    #endregion

    #region Splash Screen
    public static readonly int fadeOut = Animator.StringToHash("FadeOut");
    #endregion

    #region Menu
    public static readonly int started = Animator.StringToHash("Started");
    public static readonly int menuTapceBlinks = Animator.StringToHash("MenuTapceBlinks");
    public static readonly int menuTapceIdle = Animator.StringToHash("MenuTapceIdle");
    #endregion

    #region Set Identifier
    public static readonly int play = Animator.StringToHash("play");
    #endregion

    #region Gameplay
    public static readonly int respawn = Animator.StringToHash("Respawn");
    public static readonly int disappear = Animator.StringToHash("Disappear");
    public static readonly int appear = Animator.StringToHash("Appear");
    public static readonly int updateBonus = Animator.StringToHash("UpdateBonus");
    #endregion

    #region Ranking
    public static readonly int fall = Animator.StringToHash("Fall");
    #endregion
}
