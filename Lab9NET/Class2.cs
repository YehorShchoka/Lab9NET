namespace Lab9NET
{
    internal class CoolingSystem : IEngineWarning, ICooling
    {
        public event Action<string> MessageGenerated;
        public event Action CoolingComplete;

        double t;

        public double T
        {
            get { return t; }
            set
            {
                if (value > 0)
                    t = value;
                else throw new Exception("Температура менше за 0");
            }
        }

        public string engineWarning()
        {
            return "Система охолодження: Температура = " + t.ToString();
        }

        public string startCooling()
        {
            return "Система охолодження: Вмикаємо вентилятор на максимум!";
        }

        void reduceTemperature()
        {
            t -= 10;
        }

        public async void CoolingSystem_Event()
        {
            MessageGenerated?.Invoke(startCooling());

            while (t > 100)
            {
                MessageGenerated?.Invoke(engineWarning());
                reduceTemperature();
                await Task.Delay(1000);
            }

            MessageGenerated?.Invoke("Температура нормалізована! Поточна температура: " + t.ToString("F1") + "°C");
            CoolingComplete?.Invoke();
        }
    }
}