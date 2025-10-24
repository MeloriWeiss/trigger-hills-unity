using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class loadScene : MonoBehaviour
{
    [SerializeField] Image loadBar;
    [SerializeField] private int sceneID;

    private void Start()
    {
        loadBar.fillAmount = 0f;
        StartCoroutine(loadingProgress());
    }
    private IEnumerator loadingProgress()
    {
        AsyncOperation loading = SceneManager.LoadSceneAsync(sceneID);

        while (!loading.isDone)
        {
            loadBar.fillAmount = loading.progress / 0.9f;
            yield return null;
        }
    }
}
