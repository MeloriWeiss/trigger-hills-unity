using EvolveGames;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class RobotToolDamage : MonoBehaviour
{
    [SerializeField] private AudioSource robotDestroySound;
    private Rigidbody[] rbs;
    private GameObject player;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }
    private void OnCollisionEnter(Collision collision)
    {
        if ((collision.transform.tag == "Mutant" && RobotAttack.isAnimated) ||
                (player.GetComponent<PlayerControllerRobot>().enabled == true && collision.transform.tag == "Mutant")
                && PlayerControllerRobot.robotSpeedNull)
        {
            rbs = collision.gameObject.GetComponentsInChildren<Rigidbody>();
            collision.gameObject.GetComponent<Animator>().enabled = false;
            collision.gameObject.GetComponent<NavMeshAgent>().enabled = false;
            collision.gameObject.GetComponent<OnlyChaseBehavior>().enabled = false;
            foreach (Rigidbody rb in rbs)
            {
                rb.isKinematic = false;
                if (rb.tag == "MutantDamageItem")
                {
                    rb.GetComponent<CapsuleCollider>().enabled = false;
                }
            }
            
        }

        if (collision.transform.tag == "CanDestroyRobot" && RobotAttack.isAnimated)
        {
            collision.gameObject.GetComponent<Rigidbody>().isKinematic = false;
            robotDestroySound.Play();
        }

        if (collision.transform.tag == "CanDestroyOverdrive" && PlayerControllerRobot.robotSpeedNull)
        {
            collision.gameObject.GetComponent<Rigidbody>().isKinematic = false;
        }
    }
}
