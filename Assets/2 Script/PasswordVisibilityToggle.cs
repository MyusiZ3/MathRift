using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PasswordVisibilityToggle : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_InputField passwordInput; // Reference to the password input field
    public Image eyeIcon; // Reference to the eye icon (Image component)
    public Sprite eyeOpenSprite; // The open eye icon sprite
    public Sprite eyeClosedSprite; // The closed eye icon sprite
    public Color eyeOpenColor = Color.red; // Color for the open eye icon (red)
    public Color eyeClosedColor = Color.white; // Color for the closed eye icon (default)

    private bool isPasswordVisible = false; // Flag to check if password is visible

    // Method to toggle the visibility of the password
    public void TogglePasswordVisibility()
    {
        if (isPasswordVisible)
        {
            // Hide password (mask it)
            passwordInput.contentType = TMP_InputField.ContentType.Password;
            eyeIcon.sprite = eyeClosedSprite; // Change the eye icon to closed
            eyeIcon.color = eyeClosedColor; // Revert the color to default
        }
        else
        {
            // Show password (unmask it)
            passwordInput.contentType = TMP_InputField.ContentType.Standard;
            eyeIcon.sprite = eyeOpenSprite; // Change the eye icon to open
            eyeIcon.color = eyeOpenColor; // Change the color to red
        }

        // Apply changes
        passwordInput.ForceLabelUpdate(); // Refresh the input field to apply changes
        isPasswordVisible = !isPasswordVisible; // Toggle the password visibility flag
    }

    // Start is called before the first frame update
    void Start()
    {
        // Initially set the password to hidden (asterisks)
        passwordInput.contentType = TMP_InputField.ContentType.Password;

        // Set the eye icon to the closed eye (initially the password is hidden)
        eyeIcon.sprite = eyeClosedSprite;
        eyeIcon.color = eyeClosedColor; // Default color (non-red)
    }
}
