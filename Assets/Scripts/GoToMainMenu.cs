using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GoToMainMenu : MonoBehaviour
{
    private bool isGoing;
    private int time;

    private void Start()
    {
        isGoing = false;
        time = 10;
    }
    private void Update()
    {
        StartCoroutine(Timer());
        if (isGoing)
            SceneManager.LoadScene("Menu");
    }

    private IEnumerator Timer()
    {
        
        yield return new WaitForSeconds(time);
        isGoing = true;
    }
}
