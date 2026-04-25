using System;

namespace ModularPlumbingSystem
{
    public class WaterPump
    {
        public string Name { get; private set; }
        public bool IsRunning { get; private set; }

        public WaterPump(string name) 
        { 
            Name = name; 
            IsRunning = false; 
        }

        public void TurnOn() 
        { 
            IsRunning = true; 
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[PUMP AUTOMATION] {Name} powered ON.");
            Console.ResetColor();
        }
        
        public void TurnOff() 
        { 
            IsRunning = false; 
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[PUMP AUTOMATION] {Name} powered OFF.");
            Console.ResetColor();
        }
    }
}