using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public Slider musicSlider;
    public Slider sfxSlider;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    private const string MusicVolumeKey = "MusicVolume";
    private const string SFXVolumeKey = "SFXVolume";

    private void Awake()
    {
        // Pastikan hanya ada satu instance dari AudioManager dan jangan hancurkan saat pindah scene
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Pastikan untuk memeriksa apakah ada AudioSource dengan tag yang sesuai
        musicSource = GameObject.FindGameObjectWithTag("Music")?.GetComponent<AudioSource>();
        sfxSource = GameObject.FindGameObjectWithTag("SFX")?.GetComponent<AudioSource>();

        if (musicSource == null || sfxSource == null)
        {
            Debug.LogWarning("Tidak ada AudioSource yang ditemukan untuk Music atau SFX!");
            return;
        }

        // Mengambil volume yang disimpan sebelumnya (jika ada)
        float savedMusicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, 1f);
        float savedSFXVolume = PlayerPrefs.GetFloat(SFXVolumeKey, 1f);

        // Mengatur slider berdasarkan nilai yang disimpan
        if (musicSlider != null) musicSlider.value = savedMusicVolume;
        if (sfxSlider != null) sfxSlider.value = savedSFXVolume;

        // Mengatur volume AudioSource
        SetMusicVolume(savedMusicVolume);
        SetSFXVolume(savedSFXVolume);
    }

    public void OnMusicSliderChanged()
    {
        // volume musik
        SetMusicVolume(musicSlider.value);
        PlayerPrefs.SetFloat(MusicVolumeKey, musicSlider.value);
    }

    public void OnSFXSliderChanged()
    {
        // volume SFX
        SetSFXVolume(sfxSlider.value);
        PlayerPrefs.SetFloat(SFXVolumeKey, sfxSlider.value);
    }

    private void SetMusicVolume(float volume)
    {
        if (musicSource != null)
        {
            musicSource.volume = volume;
            Debug.Log($"Music Volume Set to: {volume}");
        }
    }

    private void SetSFXVolume(float volume)
    {
        if (sfxSource != null)
        {
            sfxSource.volume = volume;
            Debug.Log($"SFX Volume Set to: {volume}");
        }
    }
}
