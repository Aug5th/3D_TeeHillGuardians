using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class AudioManager : PresistentSingleton<AudioManager>
{

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Music Clips")]
    public AudioClip menuMusic;   // Gán nhạc dân tộc chill
    public AudioClip battleMusic; // Gán nhạc dân tộc sôi động

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Menu" || scene.name == "ChooseLevel")
        {
            PlayMusicWithFade(menuMusic);
        }
        else
        {
            PlayMusicWithFade(battleMusic);
        }
    }

    public void PlayMusicWithFade(AudioClip newClip)
    {
        if (musicSource.clip == newClip) return;
        StartCoroutine(FadeMusic(newClip));
    }

    private IEnumerator FadeMusic(AudioClip newClip)
    {
        float duration = 1.0f;
        float currentTime = 0;
        float startVolume = musicSource.volume;

        // Fade Out
        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(startVolume, 0, currentTime / duration);
            yield return null;
        }

        musicSource.Stop();
        musicSource.clip = newClip;
        musicSource.Play();

        // Fade In
        currentTime = 0;
        while (currentTime < duration)
        {
            currentTime += Time.deltaTime;
            musicSource.volume = Mathf.Lerp(0, startVolume, currentTime / duration);
            yield return null;
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
}