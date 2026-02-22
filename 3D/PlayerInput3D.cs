using UnityEngine;

public class PlayerInput3D : MonoBehaviour
{
    private CharacterController controller;
    public float speed = 5f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        Vector2 input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        Vector3 movement = new Vector3(input.x, 0, input.y).normalized * speed * Time.deltaTime;
        controller.Move(movement);
    }
}
