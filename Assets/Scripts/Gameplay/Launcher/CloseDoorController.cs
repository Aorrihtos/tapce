using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseDoorController : MonoBehaviour
{
    #region Params
    [Header("Door reference")]
    [Space(10)]
    [SerializeField] private GameObject door;
    #endregion

    void OnTriggerEnter2D(Collider2D collider)
    {
        if (collider.CompareTag("Player"))
        {
            door.SetActive(true);
        }
    }
}
