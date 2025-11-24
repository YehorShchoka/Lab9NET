using System;
using System.Windows;
using System.Windows.Controls;

namespace Lab9NET
{
    public partial class MainWindow : Window
    {
        private EngineSensor sensor;
        private Dashboard dashboard;
        private CoolingSystem cooling;
        private SafetyModule safety;

        public MainWindow()
        {
            InitializeComponent();

            sensor = new EngineSensor();
            dashboard = new Dashboard();
            cooling = new CoolingSystem();
            safety = new SafetyModule();

            sensor.OverheatWarning += dashboard.Dashboard_Event;
            sensor.OverheatWarning += cooling.CoolingSystem_Event;
            sensor.OverheatWarning += safety.SafetyModule_Event;

            sensor.CheckEngine += OnLowOilPressure;

            sensor.SensorChecked += LogTemperatureCheck;
            sensor.OilPressureChecked += LogOilPressureCheck;

            dashboard.MessageGenerated += LogMessage;
            cooling.MessageGenerated += LogMessage;
            safety.MessageGenerated += LogMessage;

            cooling.CoolingComplete += OnCoolingComplete;
        }
        private void OnLowOilPressure()
        {
            LogMessage("ДАТЧИК ДВИГУНА: Низький тиск масла! Перевірте рівень масла!");
        }

        private void btnCheckTemperature_Click(object sender, RoutedEventArgs e)
        {
            logListBox.Items.Clear();

            if (double.TryParse(txtTemperature.Text, out double temp) &&
                double.TryParse(txtOilPressure.Text, out double oilPressure))
            {
                try
                {
                    cooling.T = temp;

                    if (temp > 100)
                        btnCheckTemperature.IsEnabled = false;

                    sensor.checkEngine(temp, oilPressure);
                }
                catch (Exception ex)
                {
                    LogMessage($"ПОМИЛКА: {ex.Message}");
                }
            }
            else
            {
                LogMessage("ПОМИЛКА: Введіть коректні числові значення температури та тиску масла.");
            }
        }

        private void LogTemperatureCheck(double temp)
        {
            if (temp <= 100)
            {
                LogMessage($"Датчик температури: {temp}°C - в нормі");
            }
            else
            {
                LogMessage($"Датчик температури: {temp}°C - ПЕРЕГРІВ!");
            }
        }

        private void LogOilPressureCheck(double oilPressure)
        {
            if (oilPressure >= 1.5)
            {
                LogMessage($"Датчик тиску масла: {oilPressure} bar - в нормі");
            }
            else
            {
                LogMessage($"Датчик тиску масла: {oilPressure} bar - НИЗЬКИЙ ТИСК!");
            }
        }

        private void OnCoolingComplete()
        {
            btnCheckTemperature.IsEnabled = true;
        }

        private void LogMessage(string message)
        {
            logListBox.Items.Add($"{DateTime.Now:HH:mm:ss} {message}");
            logListBox.ScrollIntoView(logListBox.Items[logListBox.Items.Count - 1]);
        }
    }
}