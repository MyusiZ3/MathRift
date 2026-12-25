using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ConnectionManager : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject overlayKoneksi;       // Overlay koneksi error
    public TMP_Text errorText;              // Teks error di overlay

    [Header("Settings")]
    [SerializeField] private float retryInterval = 3f;  // Cek koneksi setiap 3 detik

    [Header("Audio Settings")]
    [SerializeField] private AudioClip connectionErrorSound;  // Suara saat koneksi error
    private AudioSource audioSource;

    private Coroutine connectionRoutine;    // Handle untuk coroutine pengecekan

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        // Start pengecekan koneksi secara berkala
        connectionRoutine = StartCoroutine(ConnectionCheckRoutine());
    }

    // Coroutine yang berjalan terus menerus
    IEnumerator ConnectionCheckRoutine()
    {
        while (true)
        {
            CheckConnection();
            yield return new WaitForSeconds(retryInterval);
        }
    }

    // Mengecek status koneksi internet
    void CheckConnection()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            // Tidak ada koneksi
            if (!overlayKoneksi.activeSelf)
            {
                overlayKoneksi.SetActive(true);
                errorText.text = "Network connection failed.";
                PlayConnectionErrorSound();
                Debug.Log("🚫 Tidak ada koneksi internet.");
            }
        }
        else
        {
            // Ada koneksi, sembunyikan overlay
            if (overlayKoneksi.activeSelf)
            {
                overlayKoneksi.SetActive(false);
                Debug.Log("✅ Koneksi internet terdeteksi.");
            }
        }
    }

    // Memutar suara error jika tersedia
    void PlayConnectionErrorSound()
    {
        if (audioSource != null && connectionErrorSound != null)
        {
            audioSource.PlayOneShot(connectionErrorSound);
        }
        else
        {
            Debug.LogWarning("❌ AudioSource atau clip belum di-assign.");
        }
    }

    // Dipanggil dari tombol OK di overlay
    public void CloseConnectionOverlay()
    {
        overlayKoneksi.SetActive(false);
        Debug.Log("📴 Overlay koneksi ditutup oleh pengguna.");
    }
}
