namespace Lab9NET
{
    internal class SafetyModule : IEngineWarning
    {
        public event Action<string> MessageGenerated;

        public string engineWarning()
        {
            return "Модуль безпеки: Знижуємо потужність двигуна";
        }

        public void SafetyModule_Event()
        {
            MessageGenerated?.Invoke(engineWarning());
        }
    }
}