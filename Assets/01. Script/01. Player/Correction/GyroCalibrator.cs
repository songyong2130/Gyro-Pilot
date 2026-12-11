using UnityEngine;
namespace _02_Scripts.Player.Correction
{
    /// <summary> 초기 바이어스를 측정 로직 (기본 클래스) </summary>
    public class GyroCalibrator
    {
        private readonly int targetSample;

        private Vector3 sampleSum;
        private int sampleCount;
        public Vector3 Bias {get; private set;}
        public bool IsCalibrated {get; private set;}

        public GyroCalibrator(int targetSample = 100)
        {
            this.targetSample = Mathf.Max(1, targetSample);
        }

        public void StartCalibration()
        {
            sampleSum = Vector3.zero;
            sampleCount = 0;
            Bias = Vector3.zero;
            IsCalibrated = false;
        }
        public bool AddSample(Vector3 rawData)
        {
            Debug.Log($"sample {sampleCount + 1}/{targetSample}");
            if (IsCalibrated) return false;

            sampleSum += rawData;
            sampleCount++;

            if (sampleCount < targetSample) return false;

            Bias = sampleSum / sampleCount;
            IsCalibrated = true;
            Debug.Log($"Calibration done. Bias={Bias}");

            return true;
        }
    }
}
