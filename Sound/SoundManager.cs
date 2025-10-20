using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Mirror;

public class SoundManager : MonoBehaviour
{

    public static SoundManager instance;
    
    public Sound[] sfxList, musicList;
    public AudioSource sfxAudioSource, musicAudioSource;
    public GameObject cc;

    // Start is called before the first frame update

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        
    }

    void Start()
    {
        cc = GameObject.FindGameObjectWithTag("CocPlayer");
    }


    // Update is called once per frame
    void Update()
    {
        
    }

    public void playMusic(string soundName, float volume = 1f)
    {
        Sound sound = Array.Find(musicList, x => x.name == soundName);

        if (sound == null)
        {
            Debug.Log("Cannot find music: " + soundName);
        }
        else
        {
            musicAudioSource.clip = sound.clip;
            musicAudioSource.volume = volume;
            musicAudioSource.Play();
        }
    }


    public void playSFX(string soundName, float volume, bool loop, Vector3 position)
    {   
        Sound sound = Array.Find(sfxList, x => x.name == soundName);

        if (sound == null)
        {
            Debug.Log("Cannot find sfx: " + soundName);
        }
        else
        {
            if (loop == true)
            {
                /*sfxAudioSource.loop = true;
                sfxAudioSource.clip = sound.clip;
                sfxAudioSource.volume = volume;
                
                sfxAudioSource.Play();*/

                ccPlay(sound, volume, loop);
            }
            else
            {
                //sfxAudioSource.PlayOneShot(sound.clip, volume);
                AudioSource.PlayClipAtPoint(sound.clip, position);
            }

        }
    }

   
    public void stopSFX(string soundName)
    {
        Sound sound = Array.Find(sfxList, x => x.name == soundName);
        AudioSource audioSource = cc.GetComponent<AudioSource>();
        audioSource.clip = sound.clip;
        audioSource.Stop();
    }

    public void ccPlay(Sound sound, float volume, bool loop)
    {

        AudioSource audioSource = cc.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = cc.AddComponent<AudioSource>();
        }

        audioSource.clip = sound.clip;
        audioSource.spatialBlend = 1.0f;  
        audioSource.loop = loop;
        audioSource.volume = volume;
        audioSource.Play();
    }
    
}
