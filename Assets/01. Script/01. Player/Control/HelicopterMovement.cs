using UnityEngine;
using UnityEngine.InputSystem;

public class HelicopterMovement : MonoBehaviour
{
    [SerializeField] private Transform camera;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float heightSpeed = 10f;

    private Vector2 moveInput;
    private float heightInput;

    public void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }
    public void OnHeight(InputAction.CallbackContext ctx)
    {
        heightInput = ctx.ReadValue<float>();
    }
    private void Update()
    {
        Move(); 
        ControlHeight();
    }
    private void Move()
    {
        Vector3 forward = camera.forward;
        Vector3 right = camera.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 direction = forward * moveInput.y + right * moveInput.x;

        direction = Vector3.ClampMagnitude(direction, 1f);

        transform.position += direction * moveSpeed * Time.deltaTime;
    }
    private void ControlHeight()
    {
        transform.position += Vector3.up * heightInput * heightSpeed * Time.deltaTime;
    }
}
