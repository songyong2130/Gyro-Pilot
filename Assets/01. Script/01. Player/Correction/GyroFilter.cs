using UnityEngine;

namespace _02_Scripts.Player.Correction
{
    /// <summary> GyroCalibrator에서 받은 바이어스를 Deadzone을 구성 (기본 클래스) </summary>
    public class GyroFilter
    {
        private readonly float deadZone;

        public GyroFilter(float deadZone = 0.02f)
        {
            this.deadZone = Mathf.Max(0f, deadZone);
        }

        public Vector3 Filter(Vector3 rawData, Vector3 bias)
        {
            // 1. 초기 오차 제거
            Vector3 corrected = rawData - bias;

            // 2. 축별 Dead Zone 적용
            corrected.x = ApplyDeadZone(corrected.x);
            corrected.y = ApplyDeadZone(corrected.y);
            corrected.z = ApplyDeadZone(corrected.z);

            return corrected;
        }

        private float ApplyDeadZone(float value)
        {
            float abs = Mathf.Abs(value);
            return abs < deadZone ? 0f : Mathf.Sign(value) * (abs - deadZone);
        }
    }
}
