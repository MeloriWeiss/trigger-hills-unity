using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using TMPro;

public class NewHistory : MonoBehaviour
{
    [SerializeField] private GameObject[] panels;
    [SerializeField] private GameObject[] texts;
    [SerializeField] private AudioSource music;
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Image loadBar;
    [SerializeField] private GameObject taskPanel;
    [SerializeField] private Image taskLine;
    private float timer;
    private bool asyncOperationDone;

    [SerializeField] private AudioSource[] musicAudios;
    private float musicVolume;
    private float allMusicVolume;

    private void Awake()
    {
        timer = 0;

        for (int i = 0; i < panels.Length; i++)
        {
            panels[i].SetActive(false);
        }
        for (int i = 0; i < texts.Length; i++)
        {
            texts[i].SetActive(false);
        }
        taskPanel.SetActive(false);
        taskLine.fillAmount = 0;

        loadingPanel.SetActive(false);
        loadBar.fillAmount = 0;
        asyncOperationDone = false;

        musicVolume = PlayerPrefs.GetFloat("musicVolume");
        allMusicVolume = PlayerPrefs.GetFloat("mainVolume");

        for (int i = 0; i < musicAudios.Length; i++)
        {
            musicAudios[i].volume = musicVolume * allMusicVolume;
        }
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (Input.GetKey(KeyCode.Escape) && !asyncOperationDone)
        {
            asyncOperationDone = true;
            ReadyToNextScene();
        }
        
        if (timer > 2)
        {
            taskPanel.SetActive(false);
        } else
        {
            taskPanel.SetActive(true);
            taskLine.fillAmount = timer / 2;
        }

        if (timer > 2)
        {
            texts[0].SetActive(true);
        }
        if (timer > 6)
        {
            texts[0].SetActive(false);
        }
        if (timer > 10)
        {
            texts[1].SetActive(true);
        }
        if (timer > 12)
        {
            texts[1].SetActive(false);
        }
        if (timer > 13)
        {
            panels[0].SetActive(true);
        }
        if (timer > 13.1f)
        {
            panels[0].SetActive(false);
        }
        if (timer > 13.2f)
        {
            panels[0].SetActive(true);
        }
        if (timer > 13.3f)
        {
            panels[0].SetActive(false);
        }
        if (timer > 16)
        {
            texts[2].SetActive(true);
        }
        if (timer > 17)
        {
            texts[2].SetActive(false);
        }
        if (timer > 17.1)
        {
            panels[0].SetActive(true);
        }
        if (timer > 17.2)
        {
            panels[0].SetActive(false);
        }
        if (timer > 20)
        {
            texts[3].SetActive(true);
        }
        if (timer > 24)
        {
            texts[3].SetActive(false);
            panels[1].SetActive(true);
        }
        if (timer > 24.1)
        {
            panels[1].SetActive(false);
            texts[4].SetActive(true);
        }
        if (timer > 28)
        {
            texts[4].SetActive(false);
        }
        if (timer > 29)
        {
            texts[5].SetActive(true);
        }
        if (timer > 32)
        {
            texts[5].SetActive(false);
        }
        if (timer > 33)
        {
            panels[2].SetActive(true);
        }
        if (timer > 33.1)
        {
            panels[2].SetActive(false);
        }
        if (timer > 34)
        {
            texts[6].SetActive(true);
        }
        if (timer > 37)
        {
            texts[6].SetActive(false);
        }
        if (timer > 41)
        {
            panels[3].SetActive(true);
        }
        if (timer > 41.1)
        {
            panels[3].SetActive(false);
        }
        if (timer > 42)
        {
            texts[7].SetActive(true);
        }
        if (timer > 44)
        {
            texts[7].SetActive(false);
            texts[8].SetActive(true);
        }
        if (timer > 45)
        {
            texts[8].SetActive(false);
        }
        if (timer > 46)
        {
            texts[9].SetActive(true);
        }
        if (timer > 47)
        {
            texts[9].SetActive(false);
        }

        if (timer > 52 && !asyncOperationDone)
        {
            asyncOperationDone = true;
            ReadyToNextScene();
        }
    }

    private void ReadyToNextScene()
    {
        music.Stop();
        loadingPanel.SetActive(true);
        loadBar.fillAmount = 0f;
        StartCoroutine(loadingProgress());
    }
    private IEnumerator loadingProgress()
    {
        AsyncOperation loading = SceneManager.LoadSceneAsync(PlayerPrefs.GetInt("SceneNumber"));

        while (!loading.isDone)
        {
            loadBar.fillAmount = loading.progress / 0.9f;
            yield return null;
        }
    }
}
