using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;
using EvolveGames;

public class PlayerDamage : MonoBehaviour
{
    [SerializeField] private GameObject loadPanel;
    [SerializeField] private Image loadBar;
    [SerializeField] private AudioSource playerDiedAudio;
    [SerializeField] private AudioSource playerDiedAudio2;
    [SerializeField] private GameObject playerModel;

    private GameObject cameraObj;
    public Camera camera;
    public float distance;
    public GameObject HelpText;
    public int SceneID;

    public static float playerHealth;
    public static bool gameOver;
    public Image playerHealthBar;
    private int healthRecover;
    private bool isRecover;
    private bool canDied;
    private Collider cameraCollider;


    private void Awake()
    {
        cameraObj = GameObject.FindGameObjectWithTag("MainCamera");
        loadPanel.SetActive(false);
        HelpText.SetActive(false);
    }
    void Start()
    {
        if (SceneID == 1)
            playerHealth = 10;
        else
            playerHealth = 100;
        gameOver = false;
        isRecover = false;
        healthRecover = 1;
        canDied = true;
        cameraCollider = cameraObj.GetComponent<Collider>();
        cameraCollider.enabled = false;
    }

    void Update()
    {
        if (playerHealth >= 0)
        {
            playerHealthBar.fillAmount = playerHealth / 100;
        }
        else
        {
            playerHealthBar.fillAmount = 0;
        }

        if (gameOver && canDied)
        {
            canDied = false;
            cameraCollider.enabled = true;
            cameraObj.GetComponent<Rigidbody>().isKinematic = false;
            playerModel.SetActive(false);

            if (cameraObj.GetComponent<HeadBob>().enabled)
            {
                cameraObj.GetComponent<HeadBob>().enabled = false;
                GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>().enabled = false;
            } else
            {
                cameraObj.GetComponent<HeadBobRobot>().enabled = false;
                GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerControllerRobot>().enabled = false;
            }
            playerDiedAudio.Play();
            playerDiedAudio2.Play();
            StartCoroutine(TimeToRespawn());
            //int attempt = PlayerPrefs.GetInt("attempts");
            //PlayerPrefs.SetInt("attempts", attempt + 1);
            //PlayerPrefs.Save();

            //if (PlayerPrefs.GetInt("attempts") % 5 == 0) // изменено для мема
            //{
            //    SceneManager.LoadScene("CalmnessScene");
            //}
            //else
            //{
            //loadPanel.SetActive(true);
            //loadBar.fillAmount = 0f;
            //StartCoroutine(loadingProgress());
            //}
        }

        if (playerHealth < 20 && !isRecover)
        {
            StartCoroutine(TimeToRecover());
        }

        Repair();
    }

    private IEnumerator TimeToRespawn()
    {
        yield return new WaitForSeconds(4);
        loadPanel.SetActive(true);
        loadBar.fillAmount = 0f;
        StartCoroutine(loadingProgress());
    }

    private void Repair()
    {
        RaycastHit hit;

        if (Physics.Raycast(camera.transform.position, camera.transform.forward, out hit, distance))
        {
            if (hit.transform.tag == "Repair")
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    playerHealth = 100;
                    playerHealthBar.fillAmount = playerHealth / 100;
                    hit.transform.gameObject.SetActive(false);
                }
            }

            if (hit.transform.tag == "Repair" || hit.transform.tag == "Energy")
            {
                HelpText.SetActive(true);
            }
            else
            {
                HelpText.SetActive(false);
            }
        }
    }

    private IEnumerator TimeToRecover()
    {
        isRecover = true;
        yield return new WaitForSeconds(0.5f);
        playerHealth += healthRecover;
        isRecover = false;
    }

    public static void Damage(float damageCount)
    {
        playerHealth -= damageCount;

        if (playerHealth <= 0 || (SavedScenes.sceneID == 4 && RobotDamage.robotHP <= 0))
            gameOver = true;
    }
    private IEnumerator loadingProgress()
    {
        AsyncOperation loading = SceneManager.LoadSceneAsync(SceneID);

        while (!loading.isDone)
        {
            loadBar.fillAmount = loading.progress / 0.9f;
            yield return null;
        }
    }
}
