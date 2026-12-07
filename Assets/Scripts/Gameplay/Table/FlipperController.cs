using UnityEngine;

[RequireComponent(typeof(HingeJoint2D))]
public class FlipperController : MonoBehaviour
{
    private enum FlipperSide
    {
        Left,
        Right
    }

    #region Params
    [Header("Input")]
    [Space(10)]
    [SerializeField] private GameplayInput gameplayInput;
    [SerializeField] private FlipperSide side;

    [Header("Motor settings")]
    [Space(10)]
    [SerializeField] private float motorSpeed = 1000f;
    [SerializeField] private float motorMaxTorque = 10000f;
    #endregion

    private HingeJoint2D _hingeJoint;
    private JointMotor2D _motor;

    private void Awake()
    {
        _hingeJoint = GetComponent<HingeJoint2D>();
        _motor = _hingeJoint.motor;
    }

    private void FixedUpdate()
    {
        bool isLeft = side == FlipperSide.Left;
        bool isPressed = gameplayInput != null &&
            (isLeft ? gameplayInput.LeftFlipperPressed : gameplayInput.RightFlipperPressed);

        float pressedSpeed = isLeft ? -motorSpeed : motorSpeed;
        _motor.motorSpeed = isPressed ? pressedSpeed : -pressedSpeed;
        _motor.maxMotorTorque = motorMaxTorque;
        _hingeJoint.motor = _motor;
        _hingeJoint.useMotor = true;
    }
}
