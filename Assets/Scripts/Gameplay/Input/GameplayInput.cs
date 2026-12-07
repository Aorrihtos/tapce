using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

[DisallowMultipleComponent]
[DefaultExecutionOrder(-100)]
public class GameplayInput : MonoBehaviour
{
    #region Params
    [Header("Input actions")]
    [Space(10)]
    [SerializeField] private InputActionAsset inputActions;
    #endregion

    private InputActionMap gameplay;
    private InputAction leftFlipper;
    private InputAction rightFlipper;
    private InputAction launch;
    private InputAction releaseSpinner;

    public bool LeftFlipperPressed { get; private set; }
    public bool RightFlipperPressed { get; private set; }
    public bool LaunchPressed { get; private set; }
    public event Action SpinnerReleaseRequested;

    private void Awake()
    {
        if (inputActions == null)
        {
            Debug.LogError("Assign the input actions asset to GameplayInput.", this);
            enabled = false;
            return;
        }

        gameplay = inputActions.FindActionMap("Gameplay", throwIfNotFound: true).Clone();
        leftFlipper = gameplay.FindAction("LeftFlipper", throwIfNotFound: true);
        rightFlipper = gameplay.FindAction("RightFlipper", throwIfNotFound: true);
        launch = gameplay.FindAction("Launch", throwIfNotFound: true);
        releaseSpinner = gameplay.FindAction("ReleaseSpinner", throwIfNotFound: true);
    }

    private void OnEnable()
    {
        gameplay.Enable();
        EnhancedTouchSupport.Enable();
        releaseSpinner.performed += OnReleaseSpinnerPerformed;
        Touch.onFingerDown += OnFingerDown;
    }

    private void OnDisable()
    {
        if (gameplay == null)
            return;

        releaseSpinner.performed -= OnReleaseSpinnerPerformed;
        Touch.onFingerDown -= OnFingerDown;
        gameplay.Disable();
        EnhancedTouchSupport.Disable();
        LeftFlipperPressed = false;
        RightFlipperPressed = false;
        LaunchPressed = false;
    }

    private void OnDestroy()
    {
        gameplay?.Dispose();
    }

    private void OnReleaseSpinnerPerformed(InputAction.CallbackContext _)
    {
        SpinnerReleaseRequested?.Invoke();
    }

    private void OnFingerDown(Finger _)
    {
        SpinnerReleaseRequested?.Invoke();
    }

    /// <summary>
    /// Combine keyboard actions with active touches for flippers and launch.
    /// </summary>
    private void Update()
    {
        LeftFlipperPressed = leftFlipper.IsPressed();
        RightFlipperPressed = rightFlipper.IsPressed();

        var activeTouches = Touch.activeTouches;
        LaunchPressed = launch.IsPressed() || activeTouches.Count == 2;

        int midpoint = Screen.width / 2;
        foreach (var touch in activeTouches)
        {
            float x = touch.screenPosition.x;
            if (x < midpoint)
                LeftFlipperPressed = true;
            else if (x > midpoint)
                RightFlipperPressed = true;
        }
    }

    #region Validation
    private void OnValidate()
    {
        if (inputActions == null)
            Debug.LogError("Assign the input actions asset in the Input Actions field.", this);
    }
    #endregion
}
