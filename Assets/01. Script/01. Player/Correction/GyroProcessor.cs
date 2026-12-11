using UnityEngine;
namespace _02_Scripts.Player.Correction {
    public class GyroProcessor
    {
        private readonly GyroCalibrator calibrator;
        private readonly GyroFilter filter;
        private readonly GyroIntergration integrator;

        public bool IsCalibrated => calibrator.IsCalibrated;
        public Vector3 Bias => calibrator.Bias;
        public Vector3 CurrentAngle => integrator.Angle;

        public GyroProcessor(
            int calibrationSamples = 100,
            float deadZone = 0.02f)
        {
            calibrator = new GyroCalibrator(calibrationSamples);
            filter = new GyroFilter(deadZone);
            integrator = new GyroIntergration();

            calibrator.StartCalibration();
        }

        public bool Process(Vector3 rawData, float deltaTime)
        {
            // 1. 초기 Bias 보정
            if (!calibrator.IsCalibrated)
            {
                calibrator.AddSample(rawData);
                return false;
            }

            // 2. 노이즈 제거
            Vector3 filteredData = filter.Filter(
                rawData,
                calibrator.Bias
            );

            // 3. 각속도 적분
            integrator.Integrate(filteredData, deltaTime);

            return true;
        }
        public void Reset()
        {
            calibrator.StartCalibration();
            integrator.Reset();
        }
    }
}