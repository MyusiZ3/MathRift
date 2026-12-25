using System;
using System.Collections.Generic;
using Firebase.Firestore;
using Firebase.Extensions;
using UnityEngine;



public class UserFieldAutoSetter : MonoBehaviour
{
    private FirebaseFirestore firestore;
    private string userId;

    private void Start()
    {
        firestore = FirebaseFirestore.DefaultInstance;
        userId = PlayerPrefs.GetString("UserId", "");

        if (!string.IsNullOrEmpty(userId))
        {
            CheckAndSetDefaultFields();
        }
    }

    void CheckAndSetDefaultFields()
    {
        DocumentReference docRef = firestore.Collection("users").Document(userId);
        docRef.GetSnapshotAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted && task.Result.Exists)
            {
                Dictionary<string, object> updates = new Dictionary<string, object>();
                var doc = task.Result;

                // Jika belum ada field hp
                if (!doc.ContainsField("HP"))
                    updates["HP"] = 50;

                if (!doc.ContainsField("last_health_regen_time"))
                    updates["last_health_regen_time"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

                // Tambahkan field lainnya jika perlu
                // if (!doc.ContainsField("max_stage"))
                //     updates["max_stage"] = 0;

                if (!doc.ContainsField("best_time"))
                    updates["best_time"] = "00:00";

                if (!doc.ContainsField("level"))
                    updates["level"] = 1;

                
                if (updates.Count > 0)
                {
                    docRef.UpdateAsync(updates).ContinueWithOnMainThread(updateTask =>
                    {
                        if (updateTask.IsCompleted)
                        {
                            Debug.Log("✅ Field yang belum ada berhasil ditambahkan.");
                            
                            // Cek apakah data sudah terupdate di Firestore
                            firestore.Collection("users").Document(userId).GetSnapshotAsync().ContinueWithOnMainThread(task =>
                            {
                                if (task.IsCompleted && task.Result.Exists)
                                {
                                    Debug.Log("✅ Data Firestore sudah diperbarui setelah penambahan field.");
                                }
                                else
                                {
                                    Debug.LogWarning("⚠️ Data Firestore tidak ditemukan setelah update.");
                                }
                            });
                            
                            // Memuat ulang data pengguna setelah menambah field
                            FindFirstObjectByType<MainMenuUIManager>()?.LoadUserData();
                        }
                        else
                        {
                            Debug.LogWarning("⚠️ Gagal update field: " + updateTask.Exception);
                        }
                    });
                }
                else
                {
                    Debug.Log("ℹ️ Semua field sudah lengkap.");
                }


            }
        });
    }
}
