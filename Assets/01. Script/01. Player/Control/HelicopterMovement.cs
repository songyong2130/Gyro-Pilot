using UnityEngine;
using UnityEngine.InputSystem;

public class HelicopterMovement : MonoBehaviour
{
    [SerializeField] private Transform camera;
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float acceleration = 5f;
    [SerializeField] private float deceleration = 2f;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float maxHeight = 20f;
    [SerializeField] private float minHeight = 1f;

    [SerializeField] private float heightAcceleration = 5f;
    [SerializeField] private float heightDeceleration = 3f;
    [SerializeField] private float maxHeightSpeed = 5f;

    private float currentHeightVelocity;
    private Vector3 currentVelocity;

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
    private void FixedUpdate()
    {
        Move(); 
        // ControlHeight();
    }
    private void Move()
    {
       Vector3 forward = camera.forward;
        forward.y = 0f;
        forward.Normalize();

        // 전후 가속 및 감속
        Vector3 targetVelocity = forward * moveInput.y * maxSpeed;

        float moveRate = moveInput.y != 0
            ? acceleration
            : deceleration;

        currentVelocity = Vector3.MoveTowards(
            currentVelocity,
            targetVelocity,
            moveRate * Time.fixedDeltaTime
        );

        // 상하 가속 및 감속
        float targetHeightVelocity = heightInput.y * maxHeightSpeed;

        float heightRate = heightInput.y != 0
            ? heightAcceleration
            : heightDeceleration;

        currentHeightVelocity = Mathf.MoveTowards(
            currentHeightVelocity,
            targetHeightVelocity,
            heightRate * Time.fixedDeltaTime
        );

        // 최종 이동
        Vector3 totalVelocity = currentVelocity
            + Vector3.up * currentHeightVelocity;

        Vector3 nextPosition = rb.position
            + totalVelocity * Time.fixedDeltaTime;

        // 높이 제한
        nextPosition.y = Mathf.Clamp(nextPosition.y, minHeight, maxHeight);

        rb.MovePosition(nextPosition);

        // 높이 제한에 도달하면 해당 방향 속도 제거
        if ((nextPosition.y <= minHeight && currentHeightVelocity < 0) ||
            (nextPosition.y >= maxHeight && currentHeightVelocity > 0))
        {
            currentHeightVelocity = 0f;
        }
    }
    // private void ControlHeight()
    // {
    //     float nextY = transform.position.y + heightInput.y * heightSpeed * Time.deltaTime;

    //     nextY = Mathf.Clamp(nextY, 0f, maxHeight);

    //     Vector3 position = transform.position;
        
    //     position.y = nextY;
    //     transform.position = position;
    // }
}
