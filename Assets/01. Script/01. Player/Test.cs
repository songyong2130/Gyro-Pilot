using UnityEngine;
using _02_Scripts.Plugin;
using _02_Scripts.Manager;
public class NativePluginTest : MonoBehaviour
{
    private Vector3 gyro;
    private int scan = 0;

    private void Start()
    {
        scan = NativeManager.GyroscopeStart();
        Debug.Log(scan);
    }
    private void Update()
    {
        // int result = NativeManager.GyroscopeRead(
        //     out float x,
        //     out float y,
        //     out float z
        // );

        // gyro = new Vector3(x, y, z);
        // Debug.Log($"X: {x}, Y: {y}, Z: {z}");
    }
    private void OnDestroy()
    {
        NativeManager.GyroscopeEnd();
    }
}
