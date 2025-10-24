using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Runtime.CompilerServices;
using EvolveGames;

public class MenuManager : MonoBehaviour
{
    [SerializeField] GameObject confirmPanelToPlay;
    [SerializeField] GameObject confirmPanelToExit;
    public GameObject settingsPanel;
    private Animator settingsAnimator;
    [SerializeField] private GameObject deskPanel;
    public GameObject loadingPanel;
    public Image loadBar;
    private Animator deskAnimator;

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

    [SerializeField] private GameObject musicPanel;
    [SerializeField] private GameObject managmentPanel;

    [SerializeField] private GameObject movementPanel;
    [SerializeField] private GameObject iteractionsPanel;
    [SerializeField] private GameObject interfacePanel;

    private float mainVolume;
    private float musicVolume;
    private float environmentVolume;
    private float playerVolume;
    private float interfaceVolume;

    [Header("InterfaceAudios")]
    [SerializeField] private AudioSource pressSound;
    [SerializeField] private AudioSource menuWind;

    private void Awake()
    {
        // if (!PlayerPrefs.HasKey("volumeIsSet"))

        if (PlayerPrefs.GetInt("volumeIsSet") != 2)
        {
            PlayerPrefs.SetInt("volumeIsSet", 2);

            PlayerPrefs.SetFloat("mainVolume", 1);
            PlayerPrefs.SetFloat("musicVolume", 1);
            PlayerPrefs.SetFloat("environmentVolume", 1);
            PlayerPrefs.SetFloat("playerVolume", 1);
            PlayerPrefs.SetFloat("interfaceVolume", 1);
            PlayerPrefs.Save();
        }
        deskAnimator = deskPanel.GetComponent<Animator>();
        settingsAnimator = settingsPanel.GetComponent<Animator>();

        confirmPanelToPlay.SetActive(false);
        confirmPanelToExit.SetActive(false);
        mainVolume = PlayerPrefs.GetFloat("mainVolume");
        musicVolume = PlayerPrefs.GetFloat("musicVolume");
        environmentVolume = PlayerPrefs.GetFloat("environmentVolume");
        playerVolume = PlayerPrefs.GetFloat("playerVolume");
        interfaceVolume = PlayerPrefs.GetFloat("interfaceVolume");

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
        confirmPanelToPlay.SetActive(false);
        loadingPanel.SetActive(false);

        iteractionsPanel.SetActive(false);
        interfacePanel.SetActive(false);

        allMusicVolume = PlayerPrefs.GetFloat("mainVolume");

        settingsPanel.SetActive(false);
        loadingPanel.SetActive(false);
    }
    private void Start()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;

        FirstMusicChange();
        FirstEnvironmentChange();
        FirstPlayerChange();
        FirstInterfaceChange();
    }

    public void Play()
    {
        pressSound.Play();
        PlayerPrefs.SetInt("attempts", 0);
        PlayerPrefs.SetInt("SceneNumber", 1);
        PlayerPrefs.Save();

        loadingPanel.SetActive(true);
        loadBar.fillAmount = 0f;
        StartCoroutine(loadingProgress());
    }

    public void ConfirmForPlay()
    {
        pressSound.Play();
        if (PlayerPrefs.GetInt("SceneNumber") != 0 ||
            PlayerPrefs.GetInt("SceneNumber") != 1)
        {
            confirmPanelToPlay.SetActive(true);
        }
        else
        {
            Play();
        }
    }

    public void CloseConfirmation()
    {
        pressSound.Play();
        confirmPanelToPlay.SetActive(false);
    }

    public void Continue()
    {
        pressSound.Play();
        loadingPanel.SetActive(true);
        loadBar.fillAmount = 0f;
        StartCoroutine(loadingProgressContinue());
    }

    private IEnumerator loadingProgressContinue()
    {
        AsyncOperation loading = SceneManager.LoadSceneAsync(PlayerPrefs.GetInt("SceneNumber"));

        while (!loading.isDone)
        {
            loadBar.fillAmount = loading.progress / 0.9f;
            yield return null;
        }
    }

    private IEnumerator loadingProgress()
    {
        AsyncOperation loading = SceneManager.LoadSceneAsync("NewHistory");

        while (!loading.isDone)
        {
            loadBar.fillAmount = loading.progress / 0.9f;
            yield return null;
        }
    }

    public void Settings()
    {
        pressSound.Play();
        menuWind.Play();
        settingsPanel.SetActive(true);
        settingsAnimator.SetInteger("settingsBgState", 1);
        deskAnimator.SetInteger("menuActions", 1);

        musicVolumeSlider.value = musicVolume;
        environmentVolumeSlider.value = environmentVolume;
        playerVolumeSlider.value = playerVolume;
        interfaceVolumeSlider.value = interfaceVolume;
        mainVolumeSlider.value = mainVolume;
    }

    public void ExitSettings()
    {
        pressSound.Play();
        menuWind.Play();
        deskAnimator.SetInteger("menuActions", 3);
        settingsAnimator.SetInteger("settingsBgState", 2);
        StartCoroutine(TimeToEndCloseAnim());
    }

    private IEnumerator TimeToEndCloseAnim()
    {
        yield return new WaitForSeconds(0.7f);
        settingsPanel.SetActive(false);
    }

    private void FirstMusicChange()
    {
        if (musicAudios.Length != 0)
        {
            for (int i = 0; i < musicAudios.Length; i++)
            {
                AudioSource audio = musicAudios[i];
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
                AudioSource audio = environmentAudios[i];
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
                AudioSource audio = playerAudios[i];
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
        FullScreen();
    }

    private void FullScreen()
    {
        if (Input.GetKeyDown(KeyCode.F11))
        {
            Screen.fullScreen = !Screen.fullScreen;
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
    }

    public void MusicVolumeChanged()
    {
        if (musicAudios.Length != 0)
        {
            for (int i = 0; i < musicAudios.Length; i++)
            {
                AudioSource audio = musicAudios[i];
                audio.volume = musicVolumeSlider.value * allMusicVolume;
            }

            musicVolume = musicVolumeSlider.value;
            PlayerPrefs.SetFloat("musicVolume", musicVolume);
            PlayerPrefs.Save();
        }
    }

    public void EnvironmentVolumeChanged()
    {
        if (environmentAudios.Length != 0)
        {
            for (int i = 0; i < environmentAudios.Length; i++)
            {
                AudioSource audio = environmentAudios[i];
                audio.volume = environmentVolumeSlider.value * allMusicVolume;
            }

            environmentVolume = environmentVolumeSlider.value;
            PlayerPrefs.SetFloat("environmentVolume", environmentVolume);
            PlayerPrefs.Save();
        }
    }

    public void PlayerVolumeChanged()
    {
        if (playerAudios.Length != 0)
        {
            for (int i = 0; i < playerAudios.Length; i++)
            {
                AudioSource audio = playerAudios[i];
                audio.volume = playerVolumeSlider.value * allMusicVolume;
            }

            playerVolume = playerVolumeSlider.value;
            PlayerPrefs.SetFloat("playerVolume", playerVolume);
            PlayerPrefs.Save();
        }
    }

    public void InterfaceVolumeChanged()
    {
        if (interfaceAudios.Length != 0)
        {
            for (int i = 0; i < interfaceAudios.Length; i++)
            {
                AudioSource audio = interfaceAudios[i];
                audio.volume = interfaceVolumeSlider.value * allMusicVolume;
            }

            interfaceVolume = interfaceVolumeSlider.value;
            PlayerPrefs.SetFloat("interfaceVolume", interfaceVolume);
            PlayerPrefs.Save();
        }
    }

    public void MusicButton()
    {
        pressSound.Play();
        musicPanel.SetActive(true);
        managmentPanel.SetActive(false);
    }

    public void ManagmentButton()
    {
        pressSound.Play();
        musicPanel.SetActive(false);
        managmentPanel.SetActive(true);
    }

    public void TryToExitGame()
    {
        pressSound.Play();
        confirmPanelToExit.SetActive(true);
    }

    public void NotExitGame()
    {
        pressSound.Play();
        confirmPanelToExit.SetActive(false);
    }
    public void ExitGame()
    {
        pressSound.Play();
        Application.Quit();
    }

    public void MuvementButton()
    {
        pressSound.Play();
        movementPanel.SetActive(true);
        iteractionsPanel.SetActive(false);
        interfacePanel.SetActive(false);
    }

    public void IteractionsButton()
    {
        pressSound.Play();
        movementPanel.SetActive(false);
        iteractionsPanel.SetActive(true);
        interfacePanel.SetActive(false);
    }

    public void InterfaceButton()
    {
        pressSound.Play();
        movementPanel.SetActive(false);
        iteractionsPanel.SetActive(false);
        interfacePanel.SetActive(true);
    }

    public void OnMouseOver()
    {
        pressSound.Play();
    }
}