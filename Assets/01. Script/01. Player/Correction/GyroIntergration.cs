using UnityEngine;

namespace _02_Scripts.Player.Correction
{
    /// <summary> 각 속도를 회전량으로 변환하는 로직 (기본 클래스)</summary>
    public class GyroIntergration
    {
        private Vector3 accumulatedAngle;

        public Vector3 Angle => accumulatedAngle;

        public Vector3 Integrate(Vector3 angularVelocity, float deltaTime)
        {
            if (deltaTime <= 0f)
                return accumulatedAngle;

            Vector3 deltaAngle =
                angularVelocity * deltaTime * Mathf.Rad2Deg;

            accumulatedAngle += deltaAngle;

            return accumulatedAngle;
        }

        public void Reset()
        {
            accumulatedAngle = Vector3.zero;
        }
    }
}