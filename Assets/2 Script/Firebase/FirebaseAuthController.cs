using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using Firebase.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FirebaseAuthController : MonoBehaviour
{
    [Header("Scene Configuration")]
    public string targetSceneName = "SceneA";
    public string loginSceneName = "LoginScene";

    [Header("UI Elements")]
    public TMP_InputField usernameInput, emailInput, passwordInput;
    public TMP_InputField loginEmailInput, loginPasswordInput;

    [Header("UI Panels")]
    [SerializeField] private GameObject registrationUI;
    [SerializeField] private GameObject loginUI;

    [Header("Overlay Panels")]
    public GameObject overlayKoneksi;
    public GameObject overlayPasswordSalah;
    public GameObject overlayEmailInvalid;
    public GameObject overlayPasswordKurang;
    public GameObject overlayGagalLogin;
    public GameObject overlayRegistrasiBerhasil;
    public GameObject overlayEmailDipakai;

    private FirebaseAuth auth;
    private FirebaseFirestore firestore;

    void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.Result != DependencyStatus.Available)
            {
                overlayKoneksi.SetActive(true);
                return;
            }

            auth = FirebaseAuth.DefaultInstance;
            firestore = FirebaseFirestore.DefaultInstance;

            if (auth.CurrentUser != null)
            {
                Debug.Log($"[AUTO-LOGIN] Logged in as {(auth.CurrentUser.IsAnonymous ? "Guest" : auth.CurrentUser.Email)}");
                SceneManager.LoadScene(targetSceneName);
            }
        });

        HideAllOverlays();
    }

    public void Register()
    {
        string username = usernameInput.text;
        string email = emailInput.text;
        string password = passwordInput.text;

        HideAllOverlays();

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            overlayGagalLogin.SetActive(true);
            return;
        }

        if (!IsValidEmail(email))
        {
            overlayEmailInvalid.SetActive(true);
            return;
        }

        if (password.Length <= 6)
        {
            overlayPasswordKurang.SetActive(true);
            return;
        }

        auth.CreateUserWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                HandleRegistrationError(task.Exception);
            }
            else
            {
                FirebaseUser newUser = task.Result.User;
                SaveUserData(newUser.UserId, username, email);
            }
        });
    }

    public void Login()
    {
        string email = loginEmailInput.text;
        string password = loginPasswordInput.text;

        HideAllOverlays();

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            overlayGagalLogin.SetActive(true);
            return;
        }

        auth.SignInWithEmailAndPasswordAsync(email, password).ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                HandleLoginError(task.Exception);
            }
            else
            {
                FirebaseUser user = task.Result.User;
                PlayerPrefs.SetString("UserId", user.UserId);
                FindFirstObjectByType<SceneLoader>()?.LoadSceneAsync(targetSceneName);

            }
        });
    }

    public void Logout()
    {
        auth.SignOut();
        PlayerPrefs.DeleteKey("UserId");
        SceneManager.LoadScene(loginSceneName);
    }

    public void SignInAsGuest()
    {
        HideAllOverlays();

        auth.SignInAnonymouslyAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled || task.IsFaulted)
            {
                overlayGagalLogin.SetActive(true);
                Debug.LogError("Gagal login anonymous: " + task.Exception);
                return;
            }

            FirebaseUser user = task.Result.User;
            PlayerPrefs.SetString("UserId", user.UserId);
            SaveGuestUserData(user.UserId);
            FindFirstObjectByType<SceneLoader>()?.LoadSceneAsync(targetSceneName);


        });
    }
    private void SaveUserData(string userId, string username, string email)
    {
        string userId8Digit = GenerateUserId();

        string customDocId = "registeredplayer_" + userId8Digit;
        DocumentReference docRef = firestore.Collection("users").Document(customDocId);
        PlayerPrefs.SetString("UserId", customDocId); // simpan ID untuk dipakai nanti

        // Simpan data pengguna ke Firestore
        Dictionary<string, object> user = new Dictionary<string, object>
        {
            { "user_id", userId8Digit },
            { "username", username },
            { "email", email },
            { "score", 0 },
            { "age", 12 },
            { "is_guest", false },
            { "profileImage", "Girl_2_0" } 
        };

        docRef.SetAsync(user).ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
            {
                overlayRegistrasiBerhasil.SetActive(true);
                usernameInput.text = "";
                emailInput.text = "";
                passwordInput.text = "";
                registrationUI.SetActive(false);
                loginUI.SetActive(true);
            }
            else
            {
                overlayGagalLogin.SetActive(true);
            }
        });
    }

    private void SaveGuestUserData(string userId)
    {
        string guestUsername = "Guest_" + UnityEngine.Random.Range(1000, 9999);
        string guestId = GenerateUserId();

        string customGuestId = "guestplayer_" + guestId;
        DocumentReference docRef = firestore.Collection("users").Document(customGuestId);
        PlayerPrefs.SetString("UserId", customGuestId); // simpan ID guest

        Dictionary<string, object> user = new Dictionary<string, object>
        {
            { "user_id", guestId },
            { "username", guestUsername },
            { "email", "" },
            { "score", 0 },
            { "is_guest", true },
            { "profileImage", "Girl_2_0" } // <- tambahkan field profile image
        };

        docRef.SetAsync(user).ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
            {
                Debug.Log("✅ Data guest disimpan di Firestore.");
            }
            else
            {
                Debug.LogWarning("⚠️ Gagal simpan data guest: " + task.Exception);
            }
        });
    }


    // private void SaveUserData(string userId, string username, string email)
    // {
    //     string userId8Digit = GenerateUserId();

    //     DocumentReference docRef = firestore.Collection("users").Document(userId);
    //     Dictionary<string, object> user = new Dictionary<string, object>
    //     {
    //         { "user_id", userId8Digit },
    //         { "username", username },
    //         { "email", email },
    //         { "score", 0 },
    //         { "age", 12 },
    //         { "is_guest", false }
    //     };

    //     docRef.SetAsync(user).ContinueWithOnMainThread(task =>
    //     {
    //         if (task.IsCompleted)
    //         {
    //             overlayRegistrasiBerhasil.SetActive(true);
    //             usernameInput.text = "";
    //             emailInput.text = "";
    //             passwordInput.text = "";
    //             registrationUI.SetActive(false);
    //             loginUI.SetActive(true);
    //         }
    //         else
    //         {
    //             overlayGagalLogin.SetActive(true);
    //         }
    //     });
    // }

    // private void SaveGuestUserData(string userId)
    // {
    //     string guestUsername = "Guest_" + UnityEngine.Random.Range(1000, 9999);
    //     string guestId = GenerateUserId();

    //     DocumentReference docRef = firestore.Collection("users").Document(userId);
    //     Dictionary<string, object> user = new Dictionary<string, object>
    //     {
    //         { "user_id", guestId },
    //         { "username", guestUsername },
    //         { "email", "" },
    //         { "score", 0 },
    //         { "is_guest", true }
    //     };

    //     docRef.SetAsync(user).ContinueWithOnMainThread(task =>
    //     {
    //         if (task.IsCompleted)
    //         {
    //             Debug.Log("✅ Data guest disimpan di Firestore.");
    //         }
    //         else
    //         {
    //             Debug.LogWarning("⚠️ Gagal simpan data guest: " + task.Exception);
    //         }
    //     });
    // }

    private void HandleRegistrationError(Exception exception)
    {
        string errorMsg = exception.ToString().ToLower();

        if (errorMsg.Contains("email") && errorMsg.Contains("already in use"))
        {
            overlayEmailDipakai.SetActive(true);
        }
        else if (errorMsg.Contains("invalid email"))
        {
            overlayEmailInvalid.SetActive(true);
        }
        else
        {
            overlayGagalLogin.SetActive(true);
        }
    }

    private void HandleLoginError(Exception exception)
    {
        if (exception.Message.Contains("password is invalid"))
        {
            overlayPasswordSalah.SetActive(true);
        }
        else if (exception.Message.Contains("network error"))
        {
            overlayKoneksi.SetActive(true);
        }
        else
        {
            overlayGagalLogin.SetActive(true);
        }
    }

    private void HideAllOverlays()
    {
        overlayKoneksi.SetActive(false);
        overlayPasswordSalah.SetActive(false);
        overlayEmailInvalid.SetActive(false);
        overlayPasswordKurang.SetActive(false);
        overlayGagalLogin.SetActive(false);
        overlayRegistrasiBerhasil.SetActive(false);
        overlayEmailDipakai.SetActive(false);
    }

    private bool IsValidEmail(string email)
    {
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
    }

    private string GenerateUserId()
    {
        return UnityEngine.Random.Range(10000000, 99999999).ToString();
    }
}