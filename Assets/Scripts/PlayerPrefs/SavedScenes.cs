using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SavedScenes : MonoBehaviour
{
    [SerializeField] private int currentScene;
    public static int sceneID;
    void Start()
    {
        PlayerPrefs.SetInt("SceneNumber", currentScene);
        PlayerPrefs.Save();
        sceneID = currentScene;
    }
}
