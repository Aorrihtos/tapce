using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetController : MonoBehaviour
{
    #region Params
    [Header("Game reference")]
    [Space(10)]
    [SerializeField] private GameManager _gameManager;

    [Header("Movement settings")]
    [Space(10)]
    [SerializeField] private Transform firstWaypoint;
    [SerializeField] private Transform secondWaypoint;
    [SerializeField] private bool _static = false;
    public float speed = 2f;

    [Header("Lives and reward")]
    [Space(10)]
    [SerializeField] private int _lives = 1;
    public int reward = 100;

    [Header("Hit feedback")]
    [Space(10)]
    [SerializeField] private Material hitFlashMaterial;
    [Tooltip("Seconds for each white flash and each pause.")]
    [SerializeField, Min(0f)] private float flashDuration = 0.15f;
    #endregion

    private Vector2 _waypoint1;
    private Vector2 _waypoint2;
    private Rigidbody2D _rgbody;
    private Vector2 _targetPosition;
    private bool _movingToWaypoint1 = true;
    private SpriteRenderer _spriteRenderer;
    private Material _originalMaterial;
    private bool _isProcessingHit;

    private const float HitDuration = 0.2f;
    private const int FlashCount = 2;

    void Awake()
    {
        _rgbody = gameObject.GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (firstWaypoint == null || secondWaypoint == null)
        {
            if (!_static)
                Debug.LogWarning("Assign both movement waypoints to the target.", this);
            return;
        }

        _waypoint1 = firstWaypoint.position;
        _waypoint2 = secondWaypoint.position;
        _targetPosition = _waypoint1; // Start moving to waypoint 1
    }

    private void Start()
    {
        Flip();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!_static && firstWaypoint != null && secondWaypoint != null)
            MoveBetweenWaypoints();
    }

    void MoveBetweenWaypoints()
    {
        // Move the Rigidbody2D towards the target position
        Vector2 newPosition = Vector2.MoveTowards(_rgbody.position, _targetPosition, speed * Time.fixedDeltaTime);
        _rgbody.MovePosition(newPosition);

        if (Vector2.Distance(_rgbody.position, _targetPosition) < 0.1f)
        {
            // Switch target to the other waypoint
            _movingToWaypoint1 = !_movingToWaypoint1;
            _targetPosition = _movingToWaypoint1 ? _waypoint1 : _waypoint2;

            Flip();
        }
    }

    private void Flip()
    {
        transform.localScale = new Vector3(
            -transform.localScale.x,
            transform.localScale.y,
            transform.localScale.z
        );
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isActiveAndEnabled || _isProcessingHit || !collision.collider.CompareTag("Player"))
            return;

        _isProcessingHit = true;
        StartCoroutine(RewardAndDestroy());
    }

    private IEnumerator RewardAndDestroy()
    {
        // Add points and print reward
        _gameManager.AddPoints(reward, transform.position);


        //White flash animation
        if (_spriteRenderer != null && hitFlashMaterial != null)
        {
            _originalMaterial = _spriteRenderer.sharedMaterial;
            var flashStep = new WaitForSeconds(flashDuration);

            for (int i = 0; i < FlashCount; i++)
            {
                _spriteRenderer.sharedMaterial = hitFlashMaterial;
                yield return flashStep;
                _spriteRenderer.sharedMaterial = _originalMaterial;
                yield return flashStep;
            }
        }
        else
        {
            yield return new WaitForSeconds(HitDuration);
        }

        _isProcessingHit = false;
        // Decrease lives counter and destroy if no lives
        if (--_lives <= 0) gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        if (!_isProcessingHit)
            return;

        StopAllCoroutines();
        if (_spriteRenderer != null && _spriteRenderer.sharedMaterial == hitFlashMaterial)
            _spriteRenderer.sharedMaterial = _originalMaterial;

        _isProcessingHit = false;
    }

    #region Validation
    private void OnValidate()
    {
        if (hitFlashMaterial == null)
            Debug.LogWarning("Assign Hit Flash Material to show the hit flashes.", this);

        if (_static)
            return;

        if (firstWaypoint == null)
            Debug.LogWarning("Assign the First Waypoint for this moving target.", this);

        if (secondWaypoint == null)
            Debug.LogWarning("Assign the Second Waypoint for this moving target.", this);
    }
    #endregion
}
