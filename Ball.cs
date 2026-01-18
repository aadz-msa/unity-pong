using UnityEngine;

public class Ball : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed = 5f;
    public float maxYAngle = 0.75f; // clamp value

    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody2D>();

        Launch();
    }

    void Launch()
    {
        float x = Random.value < 0.5f ? -1f : 1f;
        float y = Random.Range(-0.5f, 0.5f);

        rb.linearVelocity = new Vector2(x, y).normalized * speed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Vector2 v = rb.linearVelocity.normalized;

        // Clamp Y so it never goes too vertical
        v.y = Mathf.Clamp(v.y, -maxYAngle, maxYAngle);

        // Re-normalize to keep speed
        rb.linearVelocity = v.normalized * speed;
    }
}

