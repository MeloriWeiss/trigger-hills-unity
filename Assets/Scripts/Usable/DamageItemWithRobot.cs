using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageItemWithRobot : MonoBehaviour
{
    public float damagePlayer = 1.4f;
    public float damageRobot = 10;
    [SerializeField] private GameObject damagePanels;
    private Animator animator;
    private void Start()
    {
        animator = damagePanels.GetComponent<Animator>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            if (RobotActive.robotIsActive)
            {
                //RobotDamage.robotHP -= damageRobot;
                PlayerDamage.Damage(damagePlayer);
            } else
            {
                PlayerDamage.Damage(20);
            }
            animator.SetBool("isDied", true);
            StartCoroutine(DamagePanelsCD());
        }
    }
    private IEnumerator DamagePanelsCD()
    {
        yield return new WaitForSeconds(1);
        animator.SetBool("isDied", false);
    }
}
