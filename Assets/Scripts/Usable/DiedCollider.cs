using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiedCollider : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            PlayerDamage.gameOver = true;
        }
    }
}
