using Cinemachine;
using UnityEngine;

public class DeadZonaController : MonoBehaviour
{
    #region Params
    [Header("Game References")]
    [Space(10)]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject _playerPref;

    [Header("Respawn camera")]
    [Space(10)]
    [SerializeField] private CinemachineVirtualCamera respawnCamera;
    #endregion

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (!collider.CompareTag("Player") || gameManager == null)
            return;

        bool hasLivesRemaining = gameManager.LoseLife();

        if (!hasLivesRemaining)
            return;

        // Destroy the current player, generates new one and set the following camera
        Destroy(collider.gameObject);
        var newInstance = Instantiate(_playerPref, Vector3.zero, Quaternion.identity);
        newInstance.GetComponentInChildren<Animator>().SetTrigger(AnimatorParams.respawn);
        if (respawnCamera != null)
            respawnCamera.Follow = newInstance.transform;
    }

    #region Validation
    private void OnValidate()
    {
        if (gameManager == null)
            Debug.LogError("Assign the scene's GameManager in the Game Manager field.", this);

        if (_playerPref == null)
            Debug.LogError("Assign the ball prefab.", this);

        if (respawnCamera == null)
            Debug.LogWarning("Assign the respawn camera.", this);
    }
    #endregion
}
