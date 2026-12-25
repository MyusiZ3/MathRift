using UnityEngine;

public class ParallaxCloud : MonoBehaviour
{
    [SerializeField] private float speed = 10f; // Kecepatan gerakan awan
    [SerializeField] private float resetPositionX = 1920f; // Posisi saat reset (misalnya lebar gambar)
    [SerializeField] private float startPositionX = -1920f; // Posisi awal untuk looping

    private RectTransform rectTransform;

    void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        // Geser awan ke arah kanan setiap frame
        rectTransform.anchoredPosition += new Vector2(speed * Time.deltaTime, 0f);

        // Jika sudah melewati batas reset, kembalikan ke posisi awal
        if (rectTransform.anchoredPosition.x >= resetPositionX)
        {
            rectTransform.anchoredPosition = new Vector2(startPositionX, rectTransform.anchoredPosition.y);
        }
    }
}
