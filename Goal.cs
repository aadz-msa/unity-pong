using UnityEngine;

public class Goal : MonoBehaviour
{
    public bool isLeftGoal;
    public GameManager gameManager;
    public float ballSpeed = 5f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            // Update score
            if (isLeftGoal)
                gameManager.RightScored();
            else
                gameManager.LeftScored();

            // Reset ball position
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;
            other.transform.position = Vector2.zero;

            // Relaunch ball in random direction
            float x = Random.value < 0.5f ? -1f : 1f;
            float y = Random.Range(-0.5f, 0.5f);
            rb.linearVelocity = new Vector2(x, y).normalized * ballSpeed;
        }
    }
}


