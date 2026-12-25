using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    public GameObject loadingScreen;  // The entire loading panel
    public Slider loadingBar;         // The progress bar (Slider)
    public TMP_Text loadingText;      // Text to show loading message
    public float minLoadingTime = 3f; // Minimum loading time for visual effect

    public void LoadSceneAsync(string sceneName)
    {
        StartCoroutine(LoadSceneCoroutine(sceneName));
    }

    IEnumerator LoadSceneCoroutine(string sceneName)
    {
        loadingScreen.SetActive(true); // Show loading screen

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false; // Prevent scene from activating immediately

        float timer = 0f;
        float fakeProgress = 0f;

        while (!operation.isDone)
        {
            timer += Time.deltaTime;

            // Real progress scaled to 0-1 range (0 to 0.9)
            float realProgress = Mathf.Clamp01(operation.progress / 0.9f); // Normalize real progress (0 to 0.9) to 0-1 range
            float targetProgress = (timer < minLoadingTime) ? 
                Mathf.Lerp(0f, 0.9f, timer / minLoadingTime) : 
                realProgress;

            fakeProgress = Mathf.MoveTowards(fakeProgress, targetProgress, Time.deltaTime);

            // Update loading bar with fake progress
            loadingBar.value = fakeProgress;
            int percent = Mathf.RoundToInt(fakeProgress * 100f);
            loadingText.text = $"Loading... {percent}%";

            // If fake progress reaches 100% and real progress is close to 0.9, allow scene activation
            if (fakeProgress >= 1f && operation.progress >= 0.9f)
            {
                yield return new WaitForSeconds(0.5f); // Optional delay to show 100% before scene activation
                operation.allowSceneActivation = true; // Activate the scene
            }

            yield return null; // Wait for the next frame
        }
    }
}
