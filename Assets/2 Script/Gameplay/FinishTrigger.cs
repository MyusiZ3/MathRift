using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    [Header("Finish Scoring Manager Reference")]
    public FinishScoringManager finishScoringManager;

    // OnTriggerEnter2D untuk 2D collider
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Memeriksa apakah yang masuk adalah Player
        if (other.CompareTag("Player"))
        {
            // Memanggil fungsi TriggerFinish yang ada di FinishScoringManager
            finishScoringManager.TriggerFinish();
        }
    }
}
