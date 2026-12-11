using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicManager : MonoBehaviour
{
    private AudioSource musicSource;

    private void Awake()
    {
        musicSource = GetComponent<AudioSource>();

        musicSource.volume = PlayerPrefs.GetFloat(
            "MusicVolume", 0.4f);
    }
}