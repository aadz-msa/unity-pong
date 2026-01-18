using UnityEngine;

public class Paddle : MonoBehaviour
{
    public float speed = 8f;
    public string inputAxis; // "Vertical" or "Vertical2"

    void Update()
    {
        float move = Input.GetAxis(inputAxis);
        transform.Translate(Vector2.up * move * speed * Time.deltaTime);
    }
}

