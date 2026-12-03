using UnityEngine;

public class MusicVolumeApplier : MonoBehaviour
{
    private const string BackgroundMusicVolumeKey = "BackgroundMusicVolume";

    private void Awake()
    {
        AudioSource source = GetComponent<AudioSource>();
        source.volume = PlayerPrefs.GetFloat(BackgroundMusicVolumeKey, source.volume);
    }
}