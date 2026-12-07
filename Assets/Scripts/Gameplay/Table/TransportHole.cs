using System.Collections;
using UnityEngine;

public class TransportHole : MonoBehaviour
{

    #region Params
    [Header("Teleport destination")]
    [Space(10)]
    [SerializeField] private GameObject _destination;

    [Header("Reset timing")]
    [Space(10)]
    [SerializeField] private float _delay = 0.9f;
    #endregion

    private FixedJoint2D _joint;
    private Collider2D _entryCollider;
    private Collider2D _destinationCollider;
    private FixedJoint2D _destinationJoint;

    private void Awake()
    {
        _joint = GetComponent<FixedJoint2D>();
        if (_joint != null)
            _joint.enabled = false;

        _entryCollider = GetComponent<Collider2D>();
        if (_destination != null)
        {
            _destinationCollider = _destination.GetComponent<Collider2D>();
            _destinationJoint = _destination.GetComponent<FixedJoint2D>();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_destination == null || _joint == null || _entryCollider == null ||
            _destinationCollider == null || _destinationJoint == null || !collision.CompareTag("Player"))
            return;

        Rigidbody2D body = collision.attachedRigidbody;
        Animator animator = collision.gameObject.GetComponentInChildren<Animator>();
        if (body == null || animator == null)
            return;

        StartCoroutine(AnimateAndTeleport(collision, body, animator));
    }

    private IEnumerator AnimateAndTeleport(Collider2D collision, Rigidbody2D body, Animator animator) {

        _destinationCollider.enabled = false;

        Debug.Log(animator);

        // Stop player's movement to make sticking smooth
        body.velocity = Vector2.zero;
        body.angularVelocity = 0f;

        // Enable the fixed Joint
        _joint.connectedBody = body;
        _joint.anchor = Vector3.zero;
        _joint.enabled = true;

        // Activate animation
        animator.SetTrigger(AnimatorParams.disappear);

        // Wait for the animation to complete
        yield return new WaitForSeconds(1);

        // Disable Joint
        _joint.enabled = false;
        _joint.connectedBody = null;

        // Transport player to the other hole
        collision.gameObject.transform.position = _destination.transform.position;
        _entryCollider.enabled = false;

        // Activate destination fixed Joint
        _destinationJoint.connectedBody = body;
        _destinationJoint.anchor = Vector3.zero;
        _destinationJoint.enabled = true;

        // Activate animation
        animator.SetTrigger(AnimatorParams.appear);

        yield return new WaitForSeconds(1);

        // Disable destination Joint
        _destinationJoint.enabled = false;
        _destinationJoint.connectedBody = null;

        yield return new WaitForSeconds(Mathf.Max(0f, _delay));
        ResetColliders();

    }

    private void ResetColliders()
    {
        _destinationCollider.enabled = true;
        _entryCollider.enabled = true;
    }

    #region Validation
    private void OnValidate()
    {
        if (_destination == null)
            Debug.LogError("Assign the exit hole in the Destination field.", this);
    }
    #endregion
}
