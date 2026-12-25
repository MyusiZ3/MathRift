using UnityEngine;
using Firebase.Firestore;
using Firebase.Extensions;
using TMPro;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

public class FinishScoringManager : MonoBehaviour
{
    [Header("Waktu & Skor")] 
    public float levelTimeLimit = 300f; 
    public int levelBonusScore = 300;

    [Header("UI References")]
    public TMP_Text countdownText;
    public GameObject scoreOverlay;
    public RectTransform scoreContent; // 🎯 child dari scoreOverlay yang dianimasikan
    public TMP_Text waktuText;
    public TMP_Text bonusText;
    public TMP_Text totalText;
    public Button claimButton;

    [Header("Star System")]
    public Image star1;
    public Image star2;
    public Image star3;
    public Sprite filledStar;
    public Sprite emptyStar;

    [Header("Finish Trigger")]
    public Collider2D finishTrigger;

    private FirebaseFirestore firestore;
    private string userId;

    private float timeRemaining;
    private bool timerRunning = true;
    private int finalScore;

    void Start()
    {
        firestore = FirebaseFirestore.DefaultInstance;
        userId = PlayerPrefs.GetString("UserId", "");

        timeRemaining = levelTimeLimit;

        scoreOverlay.SetActive(false);
        claimButton.onClick.AddListener(ClaimScore);
    }

    void Update()
    {
        if (timerRunning && timeRemaining > 0f)
        {
            timeRemaining -= Time.deltaTime;
            countdownText.text = FormatTime(timeRemaining);
        }
    }

    string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        return $"{minutes:00}:{seconds:00}";
    }

    public void TriggerFinish()
    {
        timerRunning = false;

        // Hitung skor berdasarkan sisa waktu
        float timePercent = timeRemaining / levelTimeLimit;
        int timeScore = Mathf.RoundToInt(timePercent * levelBonusScore);
        finalScore = timeScore + levelBonusScore;

        ShowStars(timePercent * 100f);

        // Update UI text
        waktuText.text = FormatTime(timeRemaining);
        bonusText.text = $"+{levelBonusScore}";
        totalText.text = "0"; // Reset text

        // Tampilkan overlay
        scoreOverlay.SetActive(true);

        // Set scale awal dan animasi popup
        scoreContent.localScale = Vector3.zero;
        LeanTween.scale(scoreContent, Vector3.one, 0.5f).setEaseOutBack();


        // Text animation count-up
        LeanTween.value(0, finalScore, 1.5f)
            .setOnUpdate((float val) =>
            {
                totalText.text = Mathf.FloorToInt(val).ToString();
            })
            .setEaseOutCubic();
    }

    void ShowStars(float percent)
    {
        // Reset semua ke empty
        star1.sprite = emptyStar;
        star2.sprite = emptyStar;
        star3.sprite = emptyStar;

        if (percent >= 35f)
        {
            star1.sprite = filledStar;
            star2.sprite = filledStar;
            star3.sprite = filledStar;
        }
        else if (percent >= 30f)
        {
            star1.sprite = filledStar;
            star2.sprite = filledStar;
        }
        else
        {
            star1.sprite = filledStar;
        }

        // Animasi popup
        LeanTween.scale(star1.gameObject, Vector3.one * 1.2f, 0.5f).setEasePunch();
        LeanTween.scale(star2.gameObject, Vector3.one * 1.2f, 0.5f).setEasePunch().setDelay(0.15f);
        LeanTween.scale(star3.gameObject, Vector3.one * 1.2f, 0.5f).setEasePunch().setDelay(0.3f);
    }

    void ClaimScore()
    {
        DocumentReference docRef = firestore.Collection("users").Document(userId);

        docRef.GetSnapshotAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted && task.Result.Exists)
            {
                Dictionary<string, object> data = task.Result.ToDictionary();

                int currentScore = data.ContainsKey("score") ? Convert.ToInt32(data["score"]) : 0;
                float totalPlayTime = data.ContainsKey("total_play_time") ? Convert.ToSingle(data["total_play_time"]) : 0f;

                int newScore = currentScore + finalScore;
                float newPlayTime = totalPlayTime + (levelTimeLimit - timeRemaining);

                Dictionary<string, object> updates = new Dictionary<string, object>
                {
                    { "score", newScore },
                    { "total_play_time", newPlayTime }
                };

                docRef.UpdateAsync(updates).ContinueWithOnMainThread(updateTask =>
                {
                    if (updateTask.IsCompleted)
                        Debug.Log("✅ Score dan total time berhasil diupdate.");
                    else
                        Debug.LogError("❌ Gagal update ke Firestore: " + updateTask.Exception);
                });

                claimButton.interactable = false;
            }
        });
    }
}