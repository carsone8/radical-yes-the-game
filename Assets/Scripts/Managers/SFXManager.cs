using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SFXManager : MonoBehaviour
{
    // this is the "gameObject" that holds the SFX
    [SerializeField] AudioSource soundObject;


    // Background music variables
    AudioSource backgroundMusicManager;
    [SerializeField] AudioClip mainBackgroundMusic; //This saves the level's main music, in case the music changes for a certain section
    float backgroundMusicStoppingPoint;


    //Referencing
    private void Awake()
    {
        References.soundEffectManager = this;
        backgroundMusicManager = GetComponent<AudioSource>();
    }


    //Play the main background music at the start of the level -- given through the inspector
    private void Start()
    {
        backgroundMusicManager.clip = mainBackgroundMusic;
        backgroundMusicManager.Play();
    }


    // Plays the given sound effect at the given location, and then deletes the sound effect object after it's finished playing
    public void PlaySoundEffect(AudioClip soundEffectToPlay, Vector3 spawnTransform)
    {
        //Create new sound effect object at specified transform
        AudioSource newSoundObject = Instantiate(soundObject, spawnTransform, Quaternion.identity);

        //Assign the sound effect to the object
        newSoundObject.clip = soundEffectToPlay;

        //Play the sound effect
        newSoundObject.Play();

        //Destroy the parent object after the sound effect is finished playing
        Destroy(newSoundObject.gameObject, soundEffectToPlay.length);
    }


    // Changes the background music, as this gameObject is the one that plays the music.
    public void ChangeBackgroundMusic(AudioClip newBackgroundMusic, float delaySeconds)
    {
        StartCoroutine(DelayPlayingMusic(newBackgroundMusic, delaySeconds));
    }

    
    // Stops the music, waits a little bit, and then plays the new background music
    IEnumerator DelayPlayingMusic(AudioClip newBackgroundMusic, float duration)
    {
        backgroundMusicStoppingPoint = backgroundMusicManager.time;
        backgroundMusicManager.Stop();

        yield return new WaitForSeconds(duration);

        backgroundMusicManager.clip = newBackgroundMusic;
        backgroundMusicManager.Play();
    }


    // Changes the background music to the main one - at the point where we left off at
    public void PlayMainBackgroundMusic()
    {
        //Stop the current music
        backgroundMusicManager.Stop();

        // Play the original background music, at the point where we left off
        backgroundMusicManager.clip = mainBackgroundMusic;
        backgroundMusicManager.time = backgroundMusicStoppingPoint;
        backgroundMusicStoppingPoint = 0;
        backgroundMusicManager.Play();
    }
}
