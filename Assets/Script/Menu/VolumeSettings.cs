using UnityEngine;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [Header("Referencias")]
    public Slider volumeSlider;
    public AudioSource backgroundMusicSource;

    void Start()
    {
        if (backgroundMusicSource != null && volumeSlider != null)
        {
            volumeSlider.value = backgroundMusicSource.volume;

            volumeSlider.onValueChanged.AddListener(SetVolume);
        }
    }

    public void SetVolume(float value)
    {
        if (backgroundMusicSource != null)
        {
            backgroundMusicSource.volume = value;
        }
    }
}