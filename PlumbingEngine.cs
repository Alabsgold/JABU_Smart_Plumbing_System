using System;
using System.Collections.Generic;

namespace ModularPlumbingSystem
{
    public class PlumbingEngine
    {
        private List<PlumbingZone> _compartments;
        public IReadOnlyList<PlumbingZone> Compartments => _compartments;
        private AlertDashboard _dashboard;
        private readonly double _maxSafeFlow = 50.0;

        // NEW: Pump Management
        public WaterPump MainBoreholePump { get; private set; }

        public PlumbingEngine()
        {
            _compartments = new List<PlumbingZone>();
            _dashboard = new AlertDashboard();
            MainBoreholePump = new WaterPump("Main Campus Borehole Pump");
        }

        public void InstallCompartment(PlumbingZone zone) => _compartments.Add(zone);

        public void RunDiagnostics()
        {
            Console.WriteLine("\n[ENGINE] Running System Diagnostics...");
            foreach (var zone in _compartments)
            {
                // Check for pipe bursts and leaks
                if (!zone.IsZoneSafe(_maxSafeFlow))
                {
                    _dashboard.ShowWarning(zone.ZoneName, "Abnormal parameters detected.");
                    zone.IsolateZone(); 
                    _dashboard.ShowCriticalAlert(zone.ZoneName);
                }
                
                // NEW: Smart Tank Management
                ManageTankLevels(zone);
            }
        }

        // NEW: The logic that saves the school money
        private void ManageTankLevels(PlumbingZone zone)
        {
            var levelSensor = zone.Sensors.Find(s => s is TankLevelSensor);
            var flowSensor = zone.Sensors.Find(s => s is FlowSensor);

            if (levelSensor != null)
            {
                // 1. Prevent Overflow Waste
                if (levelSensor.Value >= 100 && MainBoreholePump.IsRunning)
                {
                    _dashboard.ShowWarning(zone.ZoneName, "Tank is FULL. Shutting off pump to prevent overflow.");
                    MainBoreholePump.TurnOff();
                }
                // 2. Automate Refilling
                else if (levelSensor.Value <= 20 && !MainBoreholePump.IsRunning)
                {
                    _dashboard.ShowWarning(zone.ZoneName, "Tank level CRITICAL (<20%). Initiating automatic pumping.");
                    MainBoreholePump.TurnOn();
                }

                // 3. Dry-Run Motor Protection (Saves the pump from burning)
                if (MainBoreholePump.IsRunning && flowSensor != null && flowSensor.Value == 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"\u26D4 [CRITICAL HARDWARE ALERT] Pump is running but NO flow detected! Shutting down to prevent motor burnout.");
                    Console.ResetColor();
                    MainBoreholePump.TurnOff();
                }
            }
        }

        public void TriggerSimulatedEvent(string zoneName, string sensorName, double value)
        {
            var zone = _compartments.Find(z => z.ZoneName == zoneName);
            var sensor = zone?.Sensors.Find(s => s.Name == sensorName);
            
            if (sensor != null)
            {
                Console.WriteLine($"\n--> EVENT: {sensorName} in {zoneName} reading updated to {value}.");
                sensor.Update(value);
                RunDiagnostics();
            }
        }
    }
}