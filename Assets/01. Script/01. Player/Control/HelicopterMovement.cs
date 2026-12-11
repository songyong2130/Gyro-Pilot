using UnityEngine;
using UnityEngine.InputSystem;

public class HelicopterMovement : MonoBehaviour
{
    [SerializeField] private Transform camera;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float heightSpeed = 10f;
    [SerializeField] private float maxHeight = 20f;

    private Vector2 moveInput;
    private Vector2 heightInput;

    public void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }
    public void OnHeight(InputAction.CallbackContext ctx)
    {
        heightInput = ctx.ReadValue<Vector2>();
    }
    private void Update()
    {
        Move(); 
        ControlHeight();
    }
    private void Move()
    {
        Vector3 forward = camera.forward;

        forward.y = 0f;
        forward.Normalize();

        Vector3 direction = forward * moveInput.y;
        direction = Vector3.ClampMagnitude(direction, 1f);

        transform.position += direction * moveSpeed * Time.deltaTime;
    }
    private void ControlHeight()
    {
        float nextY = transform.position.y + heightInput.y * heightSpeed * Time.deltaTime;

        nextY = Mathf.Clamp(nextY, 0f, maxHeight);

        Vector3 position = transform.position;
        
        position.y = nextY;
        transform.position = position;
    }
}
