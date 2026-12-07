using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BonusItemController : MonoBehaviour
{

    #region Params
    [Header("Game reference")]
    [Space(10)]
    [SerializeField] private GameManager _gameManager;

    [Header("Bonus reward")]
    [Space(10)]
    [SerializeField] private int _bonusReward;
    #endregion

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) return;

        _gameManager.SetBonusLevel(_bonusReward);

        Destroy(gameObject);
        Debug.Log("hola");
    }
}
