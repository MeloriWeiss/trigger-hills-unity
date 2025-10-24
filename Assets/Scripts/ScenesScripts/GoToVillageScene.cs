using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GoToVillageScene : MonoBehaviour
{
    [SerializeField] private GameObject loadPanel;
    public Image loadBar;

    private void Awake()
    {
        loadPanel.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            loadPanel.SetActive(true);
            loadBar.fillAmount = 0f;
            StartCoroutine(loadingProgress());
        }
    }

    private IEnumerator loadingProgress()
    {
        AsyncOperation loading = SceneManager.LoadSceneAsync("VillageScene");

        while (!loading.isDone)
        {
            loadBar.fillAmount = loading.progress / 0.9f;
            yield return null;
        }
    }
}
