using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ExitCalmnessScene : MonoBehaviour
{
    [SerializeField] private GameObject calmText;
    private bool isActive;
    private bool isUsing;
    private bool readyToLoad;
    private bool exitBool;

    public GameObject loadingPanel;
    public Image loadBar;

    private void Start()
    {
        isActive = false;
        isUsing = false;
        readyToLoad = false;
        exitBool = false;
        loadingPanel.SetActive(false);

        calmText.SetActive(false);
        StartCoroutine(TimeToShowText());
    }

    private IEnumerator TimeToShowText()
    {
        yield return new WaitForSeconds(25);
        calmText.SetActive(true);
        isActive = true;
    }

    private void Update()
    {
        if (isActive && !isUsing)
        {
            isUsing = true;
            StartCoroutine(TimeToExit());
        }

        if (readyToLoad && !exitBool)
        {
            exitBool = true;

            loadingPanel.SetActive(true);
            loadBar.fillAmount = 0f;
            StartCoroutine(ExitT());
        }
    }

    private IEnumerator TimeToExit()
    {
        yield return new WaitForSeconds(8);
        readyToLoad = true;
    }

    private IEnumerator ExitT()
    {
        AsyncOperation loading = SceneManager.LoadSceneAsync(PlayerPrefs.GetInt("SceneNumber"));

        while (!loading.isDone)
        {
            loadBar.fillAmount = loading.progress / 0.9f;
            yield return null;
        }
    }
}
