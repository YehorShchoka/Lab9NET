namespace Lab9NET
{
    delegate void MyEventHandler();
    delegate void LowOilPressureHandler();

    internal class EngineSensor : IEngineCheck
    {
        public event MyEventHandler OverheatWarning;

        public event LowOilPressureHandler CheckEngine;

        public event Action<double> SensorChecked;

        public event Action<double> OilPressureChecked;

        public void checkEngine(double t, double oilPressure)
        {
            SensorChecked?.Invoke(t);

            if (OverheatWarning != null && t > 100)
            {
                OverheatWarning();
            }

            OilPressureChecked?.Invoke(oilPressure);

            if (CheckEngine != null && oilPressure < 1.5)
            {
                CheckEngine();
            }
        }
    }
}