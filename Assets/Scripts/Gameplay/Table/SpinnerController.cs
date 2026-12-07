using System.Collections;
using UnityEngine;


public class SpinnerController : MonoBehaviour
{
    #region Params
    [Header("Input reference")]
    [Space(10)]
    [SerializeField] private GameplayInput gameplayInput;

    [Header("Spinner settings")]
    [Space(10)]
    [SerializeField] private float _speed = 2f;
    [SerializeField] private float _force = 10f;
    #endregion

    private FixedJoint2D joint;
    private Rigidbody2D stuckBody;

    private bool spinnerEnabled = true;

    void Awake()
    {
        joint = GetComponent<FixedJoint2D>();
        joint.enabled = false;
    }

    private void OnEnable()
    {
        if (gameplayInput != null)
            gameplayInput.SpinnerReleaseRequested += OnSpinnerReleaseRequested;
    }


    void FixedUpdate()
    {
        float frameRotation = _speed * Time.deltaTime;
        transform.Rotate(0, 0, frameRotation);  // Apply the rotation
    }

    private void OnDisable()
    {
        if (gameplayInput != null)
            gameplayInput.SpinnerReleaseRequested -= OnSpinnerReleaseRequested;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!joint.enabled && collision.gameObject.tag == "Player" && spinnerEnabled)
        {

            // Attach the player to this object
            Rigidbody2D playerRb = collision.rigidbody;
            if (playerRb == null)
                return;

            joint.connectedBody = playerRb;
            joint.enabled = true;
            stuckBody = playerRb;

            // Stop player's movement to make sticking smooth
            playerRb.velocity = Vector2.zero;
            playerRb.angularVelocity = 0f;
        }
    }

    private void OnSpinnerReleaseRequested()
    {
        if (joint.enabled) Unstick();
    }

    void Unstick()
    {
        if (stuckBody == null)
        {
            joint.enabled = false;
            joint.connectedBody = null;
            stuckBody = null;
            return;
        }

        spinnerEnabled = false;
        // Get PLayer's current movement direction
        Vector2 forceDirection = (stuckBody.position - (Vector2)transform.position).normalized;

        // Release the player
        joint.enabled = false;
        joint.connectedBody = null;

        // Apply force to player
        stuckBody.velocity = Vector2.zero; // Reset any existing velocity
        stuckBody.AddForce(forceDirection * _force, ForceMode2D.Impulse);
        stuckBody = null;

        StartCoroutine(TimeoutEnabled());
    }

    IEnumerator TimeoutEnabled()
    {
        yield return new WaitForSeconds(0.3f);
        spinnerEnabled = true;
    }
}
