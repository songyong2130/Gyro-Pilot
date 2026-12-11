using UnityEngine;
using UnityEngine.InputSystem;

public class HelicopterMovement : MonoBehaviour
{
    [SerializeField] private Transform camera;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float heightSpeed = 10f;

    private Vector2 moveInput;
    private Vector2 heightInput;

    public void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }
    public void OnHeight(InputAction.CallbackContext ctx)
    {
        heightInput = ctx.ReadValue<Vector2>();
        Debug.Log($"Height Input: {heightInput}");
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
        transform.position += Vector3.up * heightInput.y * heightSpeed * Time.deltaTime;
    }
}
