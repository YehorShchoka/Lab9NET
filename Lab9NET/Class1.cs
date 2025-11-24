namespace Lab9NET
{
    internal class Dashboard : IEngineWarning
    {
        public event Action<string> MessageGenerated;

        public string engineWarning()
        {
            return "Увага: перегрів двигуна!";
        }

        public void Dashboard_Event()
        {
            MessageGenerated?.Invoke("Панель приладів: Вмикаємо червону лампочку перегріву");
        }
    }
}