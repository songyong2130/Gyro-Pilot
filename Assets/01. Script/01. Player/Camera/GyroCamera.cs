using _02_Scripts.Manager;
using UnityEngine;
namespace _02_Scripts.Player.Camera {
    public class GyroCamera : MonoBehaviour
    {
        [SerializeField] private Transform camera;
        private bool canDual;

        private void Awake()
        {
            int scan = NativeManager.Scan();
            if (scan != NativeManager.success) return;

            int gyro = NativeManager.GyroscopeStart();
            if (gyro != NativeManager.success) return;

            canDual = true;
        }
        private void Update()
        {
            if (!canDual) return;

            int result = NativeManager.GyroscopeRead(out float x, out float y, out float z);

            if (result != NativeManager.success) return;

            Vector3 gyro = new Vector3(x,y,z);

            Vector3 rotate = - (gyro * Mathf.Rad2Deg * Time.deltaTime);
            camera.Rotate(rotate, Space.World);
        }
        private void OnDisable()
        {
            NativeManager.GyroscopeEnd();
            canDual = false;
        }
    }
}