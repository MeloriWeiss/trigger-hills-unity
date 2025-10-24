using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Linq;
using TMPro;

public class GoToNextSceneOnHit : MonoBehaviour
{
    [SerializeField] private int sceneID;
    [SerializeField] private GameObject loadPanel;
    [SerializeField] private TextMeshProUGUI hintText;
    [SerializeField] private GameObject hintPanel;
    public Image loadBar;
    private bool used;

    private void Awake()
    {
        loadPanel.SetActive(false);
        hintPanel.SetActive(false);
        used = false;
    }

    private void Update()
    {
        if (ToolsDifferent.canLoadNextScene && !used)
        {
            used = true;
            loadPanel.SetActive(true);
            loadBar.fillAmount = 0f;
            StartCoroutine(loadingProgress());
        }
    }

    private IEnumerator loadingProgress()
    {
        int numberOfHints = Random.Range(0, 6);
        switch (numberOfHints)
        {
            case 0:
                hintText.text = "Распоряжайся зарядом батареи рационально";
                break;
            case 1:
                hintText.text = "Внимательно следи за уровнем здоровья, иначе придётся начать уровень сначала";
                break;
            case 2:
                hintText.text = "Обращай внимание на подсказки. Они выглядят в виде белого ромбика";
                break;
            case 3:
                hintText.text = "Постоянно обращайся к списку задач. Так ты быстрее поймёшь, что тебе делать";
                break;
            case 4:
                hintText.text = "Контролируй индикатор видимости. Не дай себя обнаружить";
                break;
            case 5:
                hintText.text = "Выносливость - один из важнейших показателей. Ты не сможешь бежать бексонечно";
                break;
        }

        hintPanel.SetActive(true);
        AsyncOperation loading = SceneManager.LoadSceneAsync(sceneID);

        while (!loading.isDone)
        {
            loadBar.fillAmount = loading.progress / 0.9f;
            yield return null;
        }
    }
}