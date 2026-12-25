using System.Collections.Generic;
using Firebase.Auth;
using Firebase.Firestore;
using Firebase.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;
using System; // WAJIB untuk Convert dan TimeSpan



public class MainMenuUIManager : MonoBehaviour
{
    [Header("Menu Lobi")]
    public TMP_Text usernameText;
    public TMP_Text scoreText;
    public TMP_Text positionText;
    public TMP_Text userIdText;
    public Button copyUserIdButton; 
    public TMP_Text debugMessageText;
    public TMP_Text userIdSetting;
    public TMP_Text healthText;

    [Header("Header Profile Display")]
    public TMP_Text userIdProfileText;
    public TMP_Text usernameProfileText;
    public TMP_Text positionProfileText;
    public TMP_Text emailProfileText;
    public TMP_Text scoreprofileText;
    public TMP_Text isGuestProfileText;
    public TMP_Text levelProfileText;
    public TMP_Text maxStageProfileText;
    public TMP_Text fastestTimeProfileText;

    [Header("Edit Username Section")]
    public TMP_InputField editUsernameInput;
    public Button saveUsernameButton;
    public GameObject overlayEditSuccess;
    public GameObject overlayEditFailed;


    private FirebaseAuth auth;
    private FirebaseFirestore firestore;
    private string userId;

    // Health Settings (HP)
    private int currentHealth = 25;  // Default HP
    private int maxHealth = 50;

    [Header("Regeneration Settings")]
    [SerializeField] private float regenInterval = 60f; // Interval untuk regenerasi HP dalam detik (bisa diatur melalui Inspector)
    private float lastRegenTime = 0f; // Waktu terakhir kali regenerasi HP

    // Level Thresholds
    [Header("Level Thresholds")]
    [SerializeField] private int[] levelThresholds; // Ambang batas skor untuk naik level

    void Start()
    {
        auth = FirebaseAuth.DefaultInstance;
        firestore = FirebaseFirestore.DefaultInstance;
        userId = PlayerPrefs.GetString("UserId", "");

        if (string.IsNullOrEmpty(userId))
        {
            Debug.LogWarning("❌ UserId tidak ditemukan di PlayerPrefs.");
            return;
        }
        if (saveUsernameButton != null)
        {
            saveUsernameButton.onClick.AddListener(UpdateUsername);
        }
        if (copyUserIdButton != null)
        {
            copyUserIdButton.onClick.AddListener(() => CopyUserIdToClipboard(userIdSetting.text));
        }
         // Pastikan debug message awalnya kosong
        if (debugMessageText != null)
        {
            debugMessageText.text = ""; // Kosongkan pesan debug saat awal
        }


        LoadUserData();
    }

    public void LoadUserData()
    {
        firestore.Collection("users").Document(userId).GetSnapshotAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted && task.Result.Exists)
            {
                Dictionary<string, object> userData = task.Result.ToDictionary();

                // Ambil data pengguna
                string username = userData.ContainsKey("username") ? userData["username"].ToString() : "Unknown";
                int score = userData.ContainsKey("score") ? int.Parse(userData["score"].ToString()) : 0;
                string userId8 = userData.ContainsKey("user_id") ? userData["user_id"].ToString() : "N/A";
                string email = userData.ContainsKey("email") ? userData["email"].ToString() : "";
                bool isGuest = userData.ContainsKey("is_guest") ? (bool)userData["is_guest"] : true;

                // Posisi berdasarkan skor
                int position = CalculatePosition(score);

                // Health (HP) - Default 50/50
                currentHealth = userData.ContainsKey("HP") ? (int)userData["HP"] : 50;

                // Menampilkan ke UI
                usernameText.text = $"{username}";
                scoreText.text = $"Skor: {score}";
                positionText.text = $"#{position}";
                userIdText.text = $"#{userId8}";
                userIdSetting.text = $"#{userId8}";
                healthText.text = $"{currentHealth}/{maxHealth}";

                // Profil
                userIdProfileText.text = $"#{userId8}";
                positionProfileText.text = $"#{position}";
                isGuestProfileText.text = isGuest ? "GUEST" : "REGISTERED";
                emailProfileText.text = isGuest ? "Email: - (Guest)" : $"{email}";
                scoreprofileText.text = $"{score}";
                usernameProfileText.text = $"{username}";

                // Level berdasarkan skor
                int level = CalculateLevel(score);
                levelProfileText.text = $"{level}";

                // Menampilkan Stage dan Waktu Tercepat
                string maxStage = userData.ContainsKey("max_stage") ? userData["max_stage"].ToString() : "0";
                float totalTime = userData.ContainsKey("total_play_time") ? Convert.ToSingle(userData["total_play_time"]) : 0f;
                TimeSpan timeSpan = TimeSpan.FromSeconds(totalTime);
                fastestTimeProfileText.text = $"{timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";


              

                // Mengambil waktu terakhir kali regenerasi HP
                lastRegenTime = userData.ContainsKey("last_health_regen_time") ? float.Parse(userData["last_health_regen_time"].ToString()) : Time.time;
            }
            else
            {
                Debug.LogWarning("⚠️ Gagal mengambil data user: " + task.Exception);
            }
        });
    }

    private void CopyUserIdToClipboard(string textToCopy)
    {
        // Menyalin hanya teks User ID ke clipboard
        GUIUtility.systemCopyBuffer = textToCopy;
        Debug.Log($"User ID disalin ke clipboard: {textToCopy}");

        // Menampilkan pesan debug ke UI
        if (debugMessageText != null)
        {
            debugMessageText.text = "UID copied to clipboard!";
        }

        // Memanggil untuk menyembunyikan pesan debug setelah beberapa detik
        Invoke(nameof(HideDebugMessage), 2f); // Pesan akan menghilang setelah 2 detik
    }

    private void HideDebugMessage()
    {
        // Menghilangkan pesan debug
        if (debugMessageText != null)
        {
            debugMessageText.text = "";
        }
    }


    private void UpdateUsername()
    {
        string newUsername = editUsernameInput.text.Trim();

        if (string.IsNullOrEmpty(newUsername))
        {
            ShowUsernameOverlay(false);
            Debug.LogWarning("❌ Username baru tidak boleh kosong.");
            return;
        }

        firestore.Collection("users").Document(userId).UpdateAsync(new Dictionary<string, object>
        {
            { "username", newUsername }
        }).ContinueWithOnMainThread(task =>
        {
            if (task.IsCompletedSuccessfully)
            {
                ShowUsernameOverlay(true);
                usernameText.text = newUsername;
                usernameProfileText.text = newUsername;
                
                // Kosongkan input field setelah update berhasil
                editUsernameInput.text = "";

            }
            else
            {
                ShowUsernameOverlay(false);
                Debug.LogError("❌ Gagal update username: " + task.Exception);
            }
        });
    }


    private void ShowUsernameOverlay(bool success)
    {
        if (overlayEditSuccess != null) overlayEditSuccess.SetActive(success);
        if (overlayEditFailed != null) overlayEditFailed.SetActive(!success);

        // Otomatis hilang setelah 2 detik
        Invoke(nameof(HideUsernameOverlays), 2f);
    }

    private void HideUsernameOverlays()
    {
        if (overlayEditSuccess != null) overlayEditSuccess.SetActive(false);
        if (overlayEditFailed != null) overlayEditFailed.SetActive(false);
    }


    int CalculatePosition(int score)
    {
        // Ini adalah contoh perhitungan posisi berdasarkan skor
        if (score >= 1000)
            return 1;
        else if (score >= 500)
            return 2;
        else
            return 3;
    }

    // Menentukan level berdasarkan skor
    int CalculateLevel(int score)
    {
        // Periksa level berdasarkan threshold yang diatur di Inspector
        for (int i = 0; i < levelThresholds.Length; i++)
        {
            if (score < levelThresholds[i])
            {
                return i + 1; // Level dihitung dari 1
            }
        }
        return levelThresholds.Length + 1; // Jika skor lebih tinggi dari semua ambang batas, level tertinggi
    }

    void Update()
    {
        // Mengecek apakah waktu regenerasi telah tercapai
        if (Time.time - lastRegenTime >= regenInterval)
        {
            RegenerateHealth();
        }
    }

    void RegenerateHealth()
    {
        // Jika HP masih dibawah maxHealth, regenerasi 1 HP
        if (currentHealth < maxHealth)
        {
            currentHealth++;
            healthText.text = $"HP: {currentHealth}/{maxHealth}";

            // Update ke Firestore
            UpdateHealthInFirestore(currentHealth);

            // Update waktu terakhir regenerasi HP
            lastRegenTime = Time.time;

            // Simpan waktu terakhir regenerasi HP ke Firestore
            firestore.Collection("users").Document(userId).UpdateAsync("last_health_regen_time", lastRegenTime);
        }
    }

    void UpdateHealthInFirestore(int health)
    {
        // Update HP ke Firestore
        firestore.Collection("users").Document(userId).UpdateAsync("HP", health).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                Debug.LogWarning("❌ Gagal update HP: " + task.Exception);
            }
        });
    }
}
