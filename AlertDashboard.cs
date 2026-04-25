using System;

namespace ModularPlumbingSystem
{
    public class AlertDashboard
    {
        public void ShowWarning(string location, string reason)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\u26A0\uFE0F [WARNING] Issue in {location}: {reason}");
            Console.ResetColor();
        }

        public void ShowCriticalAlert(string location)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\u26D4 [CRITICAL] {location} compromised! Valve shut off automatically.\a");
            Console.ResetColor();
        }
    }
}