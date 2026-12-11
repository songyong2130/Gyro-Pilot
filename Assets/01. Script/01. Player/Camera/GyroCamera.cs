using _02_Scripts.Manager;
using _02_Scripts.Player.Correction;
using UnityEngine;
namespace _02_Scripts.Player.Camera {
    public class GyroCamera : MonoBehaviour
    {
        [SerializeField] private Transform camera;

        private GyroProcessor processor;
        private bool canDual;
        private Quaternion initialRotation;

        private void OnEnable()
        {
            if (NativeManager.Scan() != NativeManager.success) return;
            if (NativeManager.GyroscopeStart() != NativeManager.success) return;
            canDual = true;
        }
        private void Awake()
        {
            processor = new GyroProcessor(100, 0.02f);
            initialRotation = camera.localRotation;
            Debug.Log($"GyroCamera Awake on {name}, id={GetEntityId()}");
        }

        private void Update()
        {
            Debug.Log($"canDual={canDual}");
            if (!canDual) return;
            Debug.Log($"calibrated: {processor.IsCalibrated}");

            int result = NativeManager.GyroscopeRead(
                out float x, out float y, out float z);

            if (result != NativeManager.success) return;

            Vector3 gyro = new Vector3(-x, y, z);
            Debug.Log($"read={result}/{NativeManager.success}, calibrated={processor.IsCalibrated}, frame={Time.frameCount}");

            bool ready = processor.Process(gyro, Time.deltaTime);   // ← 이 줄이 빠져 있었음
            if (!ready) return;

            Vector3 angle = processor.CurrentAngle; // 누적이 아닌 프레임당 변화량
            float yaw = angle.y;
            float pitch  = Mathf.Clamp(angle.x, -85f, 85f);

            camera.localRotation =
                initialRotation * Quaternion.Euler(pitch, yaw, 0f);
        }

        private void OnDisable()
        {
            if (!canDual) return;

            NativeManager.GyroscopeEnd();
            canDual = false;
        }
    }
}