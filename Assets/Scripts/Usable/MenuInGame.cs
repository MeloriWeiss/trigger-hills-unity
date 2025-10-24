using EvolveGames;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuInGame : MonoBehaviour
{
    [SerializeField] AudioSource[] musicAudios;
    [SerializeField] AudioSource[] environmentAudios;
    [SerializeField] AudioSource[] playerAudios;
    [SerializeField] AudioSource[] interfaceAudios;
    public Slider mainVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider environmentVolumeSlider;
    public Slider playerVolumeSlider;
    public Slider interfaceVolumeSlider;
    private float allMusicVolume;

    [SerializeField] private GameObject menuPanel;
    private bool isActive;

    [SerializeField] private AudioSource pressSound;
    [SerializeField] private GameObject musicPanel;
    [SerializeField] private GameObject managmentPanel;
    [SerializeField] private GameObject confirmationPanel;

    [SerializeField] private GameObject movementPanel;
    [SerializeField] private GameObject iteractionsPanel;
    [SerializeField] private GameObject interfacePanel;

    [SerializeField] private GameObject loadPanel;
    [SerializeField] private Image loadBar;

    private float mainVolume;
    private float musicVolume;
    private float environmentVolume;
    private float playerVolume;
    private float interfaceVolume;

    private bool methodsUsed;

    [SerializeField] private GameObject taskPanel;
    [SerializeField] private GameObject tasksText;
    [SerializeField] private Image taskLineBar;
    public static bool newTask;
    private float taskLineBarValue;
    private bool canFill;
    private AudioSource audio;

    private void Awake()
    {
        mainVolume = PlayerPrefs.GetFloat("mainVolume");
        musicVolume = PlayerPrefs.GetFloat("musicVolume");
        environmentVolume = PlayerPrefs.GetFloat("environmentVolume");
        playerVolume = PlayerPrefs.GetFloat("playerVolume");
        interfaceVolume = PlayerPrefs.GetFloat("interfaceVolume");

        menuPanel.SetActive(false);
        isActive = false;

        mainVolumeSlider.minValue = 0;
        mainVolumeSlider.maxValue = 1;

        musicVolumeSlider.minValue = 0;
        musicVolumeSlider.maxValue = 1;

        environmentVolumeSlider.minValue = 0;
        environmentVolumeSlider.maxValue = 1;

        playerVolumeSlider.minValue = 0;
        playerVolumeSlider.maxValue = 1;

        interfaceVolumeSlider.minValue = 0;
        interfaceVolumeSlider.maxValue = 1;

        managmentPanel.SetActive(false);
        confirmationPanel.SetActive(false);
        loadPanel.SetActive(false);

        iteractionsPanel.SetActive(false);
        interfacePanel.SetActive(false);

        allMusicVolume = PlayerPrefs.GetFloat("mainVolume");

        methodsUsed = true;

        taskPanel.SetActive(false);
        tasksText.SetActive(false);
        newTask = false;
        taskLineBar.fillAmount = 0;
        taskLineBarValue = 0;
        canFill = false;
        Time.timeScale = 1;
    }

    private void Start()
    {
        FirstMusicChange();
        FirstEnvironmentChange();
        FirstPlayerChange();
        FirstInterfaceChange();
    }

    private void FirstMusicChange()
    {
        if (musicAudios.Length != 0)
        {
            for (int i = 0; i < musicAudios.Length; i++)
            {
                audio = musicAudios[i];
                audio.volume = musicVolume * allMusicVolume;
            }
        }
    }

    private void FirstEnvironmentChange()
    {
        if (environmentAudios.Length != 0)
        {
            for (int i = 0; i < environmentAudios.Length; i++)
            {
                audio = environmentAudios[i];
                audio.volume = environmentVolume * allMusicVolume;
            }

        }
    }
    private void FirstPlayerChange()
    {
        if (playerAudios.Length != 0)
        {
            for (int i = 0; i < playerAudios.Length; i++)
            {
                audio = playerAudios[i];

                audio.volume = playerVolume * allMusicVolume;
            }
        }
    }
    private void FirstInterfaceChange()
    {
        if (interfaceAudios.Length != 0)
        {
            for (int i = 0; i < interfaceAudios.Length; i++)
            {
                AudioSource audio = interfaceAudios[i];
                audio.volume = interfaceVolume * allMusicVolume;
            }
        }
    }
    private void Update()
    {
        Menu();
        FullScreen();
        OverDriveVolume();
        TaskPanel();
    }

    private void Menu()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isActive)
            {
                Time.timeScale = 0;

                menuPanel.SetActive(true);
                isActive = true;

                UnityEngine.Cursor.lockState = CursorLockMode.None;
                UnityEngine.Cursor.visible = true;

                musicVolumeSlider.value = musicVolume;
                environmentVolumeSlider.value = environmentVolume;
                playerVolumeSlider.value = playerVolume;
                interfaceVolumeSlider.value = interfaceVolume;
                mainVolumeSlider.value = mainVolume;

                for (int i = 0; i < musicAudios.Length; i++)
                {
                    audio = musicAudios[i];
                    audio.volume = musicVolume * 0;
                }

                for (int i = 0; i < environmentAudios.Length; i++)
                {
                    audio = environmentAudios[i];
                    audio.volume = environmentVolume * 0;
                }

                for (int i = 0; i < playerAudios.Length; i++)
                {
                    audio = playerAudios[i];
                    audio.volume = playerVolume * 0;
                }
            }
            else
            {
                Time.timeScale = 1;

                FirstMusicChange();
                FirstEnvironmentChange();
                FirstPlayerChange();
                FirstInterfaceChange();

                menuPanel.SetActive(false);
                isActive = false;
                confirmationPanel.SetActive(false);

                UnityEngine.Cursor.lockState = CursorLockMode.Locked;
                UnityEngine.Cursor.visible = false;
            }
        }
    }

    private void FullScreen()
    {
        if (Input.GetKeyDown(KeyCode.F11))
        {
            Screen.fullScreen = !Screen.fullScreen;
        }
    }

    private void OverDriveVolume()
    {
        if (SavedScenes.sceneID == 4)
        {
            if (PlayerControllerRobot.overdriveSoundIsPlaying && RobotActive.robotIsActive)
            {
                methodsUsed = false;
                for (int i = 0; i < musicAudios.Length; i++)
                {
                    audio = musicAudios[i];
                    audio.volume = musicVolume * allMusicVolume * 0.1f;
                }

                for (int i = 0; i < environmentAudios.Length; i++)
                {
                    audio = environmentAudios[i];
                    audio.volume = environmentVolume * allMusicVolume * 0.1f;
                }

                for (int i = 0; i < playerAudios.Length; i++)
                {
                    audio = playerAudios[i];
                    if (audio.name == "Overdrive")
                    {
                        audio.volume = playerVolume * allMusicVolume;
                    }
                    else
                    {
                        audio.volume = playerVolume * allMusicVolume * 0.1f;
                    }
                }
            }
            else if (!methodsUsed)
            {
                methodsUsed = true;
                FirstMusicChange();
                FirstEnvironmentChange();
                FirstPlayerChange();
            }
        }
    }

    private void TaskPanel()
    {
        if (Input.GetKey(KeyCode.Tab))
        {
            taskPanel.SetActive(true);
        }
        else
        {
            taskPanel.SetActive(false);
        }

        if (newTask)
        {
            tasksText.SetActive(true);
            newTask = false;
            canFill = true;
        }

        if (canFill && taskLineBarValue < 100)
        {
            taskLineBarValue += Time.deltaTime * 20;
            taskLineBar.fillAmount += Time.deltaTime / 5;
        } else
        {
            taskLineBarValue = 0;
            taskLineBar.fillAmount = 0;
            tasksText.SetActive(false);
            canFill = false;
        }
    }

    public void MainVolumeChanged()
    {
        allMusicVolume = mainVolumeSlider.value;
        mainVolume = mainVolumeSlider.value;
        PlayerPrefs.SetFloat("mainVolume", allMusicVolume);
        PlayerPrefs.Save();

        MusicVolumeChanged();
        EnvironmentVolumeChanged();
        PlayerVolumeChanged();
        InterfaceVolumeChanged();
    }

    public void MusicVolumeChanged()
    {
        if (musicAudios.Length != 0)
        {
            for (int i = 0; i < musicAudios.Length; i++)
            {
                audio = musicAudios[i];
                audio.volume = musicVolumeSlider.value * allMusicVolume;
            }
        }

        musicVolume = musicVolumeSlider.value;
        PlayerPrefs.SetFloat("musicVolume", musicVolume);
        PlayerPrefs.Save();
    }

    public void EnvironmentVolumeChanged()
    {
        if (environmentAudios.Length != 0)
        {
            for (int i = 0; i < environmentAudios.Length; i++)
            {
                audio = environmentAudios[i];
                audio.volume = environmentVolumeSlider.value * allMusicVolume;
            }
        }

        environmentVolume = environmentVolumeSlider.value;
        PlayerPrefs.SetFloat("environmentVolume", environmentVolume);
        PlayerPrefs.Save();
    }

    public void PlayerVolumeChanged()
    {
        if (playerAudios.Length != 0)
        {
            for (int i = 0; i < playerAudios.Length; i++)
            {
                audio = playerAudios[i];

                audio.volume = playerVolumeSlider.value * allMusicVolume;
            }
        }

        playerVolume = playerVolumeSlider.value;
        PlayerPrefs.SetFloat("playerVolume", playerVolume);
        PlayerPrefs.Save();
    }

    public void InterfaceVolumeChanged()
    {
        if (interfaceAudios.Length != 0)
        {
            for (int i = 0; i < interfaceAudios.Length; i++)
            {
                audio = interfaceAudios[i];

                audio.volume = interfaceVolumeSlider.value * allMusicVolume;
            }
        }

        interfaceVolume = interfaceVolumeSlider.value;
        PlayerPrefs.SetFloat("playerVolume", interfaceVolume);
        PlayerPrefs.Save();
    }

    public void MusicButton()
    {
        musicPanel.SetActive(true);
        managmentPanel.SetActive(false);
        pressSound.Play();
    }

    public void ManagmentButton()
    {
        musicPanel.SetActive(false);
        managmentPanel.SetActive(true);
        pressSound.Play();
    }

    public void ToMainMenu()
    {
        confirmationPanel.SetActive(true);
        pressSound.Play();
    }

    public void Back()
    {
        confirmationPanel.SetActive(false);
        pressSound.Play();
    }
    public void Exit()
    {
        loadPanel.SetActive(true);
        loadBar.fillAmount = 0f;
        StartCoroutine(loadingProgress());
        pressSound.Play();
    }

    public void MuvementButton()
    {
        movementPanel.SetActive(true);
        iteractionsPanel.SetActive(false);
        interfacePanel.SetActive(false);
        pressSound.Play();
    }

    public void IteractionsButton()
    {
        movementPanel.SetActive(false);
        iteractionsPanel.SetActive(true);
        interfacePanel.SetActive(false);
        pressSound.Play();
    }

    public void InterfaceButton()
    {
        movementPanel.SetActive(false);
        iteractionsPanel.SetActive(false);
        interfacePanel.SetActive(true);
        pressSound.Play();
    }

    private IEnumerator loadingProgress()
    {
        AsyncOperation loading = SceneManager.LoadSceneAsync(0);

        while (!loading.isDone)
        {
            loadBar.fillAmount = loading.progress / 0.9f;
            yield return null;
        }
    }
}