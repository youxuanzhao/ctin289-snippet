using UnityEngine;

public class PlayerInput2D : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 5f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        Vector2 input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        Vector2 movement = input.normalized * speed * Time.deltaTime;
        rb.MovePosition(rb.position + movement);
    }
}