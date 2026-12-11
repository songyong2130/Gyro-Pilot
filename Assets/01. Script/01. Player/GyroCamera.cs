using _02_Scripts.Manager;
using UnityEngine;

public class GyroCamera : MonoBehaviour
{
    [SerializeField] private Transform camera;

    private void Awake()
    {
        NativeManager.GyroscopeStart();
    }
    private void Update()
    {
        NativeManager.GyroscopeRead(out float x, out float y, out float z);

        Vector3 gyro = new Vector3(x,y,z);

        Vector3 rotate = - (gyro * Mathf.Rad2Deg * Time.deltaTime);
        camera.Rotate(rotate, Space.World);
    }
    private void OnDisable()
    {
        NativeManager.GyroscopeEnd();
    }
}
