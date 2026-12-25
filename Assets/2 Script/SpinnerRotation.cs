using UnityEngine;
using UnityEngine.UI;

public class SpinnerRotation : MonoBehaviour
{
    public Image spinnerImage;  // The image of the spinner (circle)
    public float rotationSpeed = 200f;  // Speed of the rotation (adjustable)

    void Update()
    {
        // Rotate the image around the Z-axis (for 2D rotation)
        spinnerImage.transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }
}
