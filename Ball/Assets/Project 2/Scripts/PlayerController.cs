using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    CharacterController controller;
    Vector2 moveInput;

    private float speed = 2f;
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    public void OnAWSD(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
    // Update is called once per frame
    void Update()
    {
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        controller.Move(move * speed * Time.deltaTime);
    }
}
