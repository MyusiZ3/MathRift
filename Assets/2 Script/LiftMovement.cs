using UnityEngine;

public class LiftMovement : MonoBehaviour
{
    public float speed = 2f;
    public float height = 5f;

    private Vector3 startPos;
    private bool goingUp = true;

    private GameObject playerOnLift;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        Vector3 movement;

        if (goingUp)
        {
            movement = Vector3.up * speed * Time.deltaTime;
            transform.position += movement;

            if (transform.position.y >= startPos.y + height)
                goingUp = false;
        }
        else
        {
            movement = Vector3.down * speed * Time.deltaTime;
            transform.position += movement;

            if (transform.position.y <= startPos.y)
                goingUp = true;
        }

        // Dorong player secara halus
        if (playerOnLift != null)
        {
            Rigidbody2D rb = playerOnLift.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity += new Vector2(0f, movement.y);
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerOnLift = collision.gameObject;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerOnLift = null;
        }
    }
}
