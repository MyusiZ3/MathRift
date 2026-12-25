using UnityEngine;
using UnityEngine.UI;

public class OpenURLButton : MonoBehaviour
{
    public Button[] buttons;  // Array tombol-tombol yang akan mengarah ke URL
    public string[] urls;     // Array URL yang akan dibuka sesuai dengan tombol

    void Start()
    {
        // Pastikan jumlah tombol dan URL sama
        if (buttons.Length != urls.Length)
        {
            Debug.LogError("Jumlah tombol dan URL tidak cocok!");
            return;
        }

        // Menambahkan event listener untuk setiap tombol
        for (int i = 0; i < buttons.Length; i++)
        {
            int index = i; // Membuat index lokal untuk listener
            buttons[i].onClick.AddListener(() => OpenURL(urls[index]));
        }
    }

    // Fungsi untuk membuka URL
    void OpenURL(string url)
    {
        // Membuka URL di browser default
        Application.OpenURL(url);
        Debug.Log($"Membuka URL: {url}");
    }
}
