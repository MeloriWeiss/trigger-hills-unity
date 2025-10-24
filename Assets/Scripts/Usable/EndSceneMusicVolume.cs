using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndSceneMusicVolume : MonoBehaviour
{
    [SerializeField] private AudioSource[] musicAudios;
    private float musicVolume;
    private float allMusicVolume;


    private void Awake()
    {
        musicVolume = PlayerPrefs.GetFloat("musicVolume");
        allMusicVolume = PlayerPrefs.GetFloat("mainVolume");

        for (int i = 0; i < musicAudios.Length; i++)
        {
            musicAudios[i].volume = musicVolume * allMusicVolume;
        }
    }
}
