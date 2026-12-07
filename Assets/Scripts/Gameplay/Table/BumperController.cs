using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class BumperController : MonoBehaviour
{

    #region Params
    [Header("Game reference")]
    [Space(10)]
    [SerializeField] private GameManager _gameManager;

    [Header("Reward settings")]
    [Space(10)]
    public int reward = 100;
    public float timeout = 0.5f;
    #endregion

    private bool _canReward = true;


    private void OnCollisionEnter2D(Collision2D collision)
    {

        if (collision.collider.CompareTag("Player") && _canReward)
        {
            // Apply the collision
            var playerRbody = collision.rigidbody;
            Vector2 direction = (playerRbody.position - (Vector2)transform.position).normalized;
            // Preserve the previous impulse strength while keeping the push radial.
            float impulseStrength = Vector2.Scale(direction, Vector2.Max(playerRbody.velocity, Vector2.one)).magnitude;
            playerRbody.AddForce(direction * impulseStrength, ForceMode2D.Impulse);

            // Add points to counter and display reward
            _gameManager.AddPoints(reward, transform.position);

            // Timeout management
            StartCoroutine(ManageTimeout());
        }
    }

    private IEnumerator ManageTimeout() { 
        _canReward = false;
        yield return new WaitForSeconds(timeout);
        _canReward = true;
    }
}
