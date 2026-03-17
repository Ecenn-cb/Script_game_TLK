using UnityEngine;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    public Slider slider;

    void Start()
    {
        // ambil volume yang tersimpan
        float volume = PlayerPrefs.GetFloat("volume", 1f);

        // set slider sesuai volume
        slider.value = volume;

        // set volume ke musik
        SetVolume(volume);
    }

    public void SetVolume(float value)
    {
        // ambil AudioSource dari MusicManager
        if (MusicManager.instance != null)
        {
            AudioSource audio = MusicManager.instance.GetComponent<AudioSource>();
            audio.volume = value;
        }

        // simpan volume
        PlayerPrefs.SetFloat("volume", value);
    }
}