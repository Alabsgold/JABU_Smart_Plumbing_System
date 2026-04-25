using System;

namespace ModularPlumbingSystem
{
    public interface ISensor
    {
        string Name { get; }
        double Value { get; }
        void Update(double newValue);
    }

    public class FlowSensor : ISensor
    {
        public string Name { get; private set; }
        public double Value { get; private set; } 
        public FlowSensor(string name) { Name = name; Value = 0; }
        public void Update(double newValue) => Value = newValue;
    }

    public class MoistureSensor : ISensor
    {
        public string Name { get; private set; }
        public double Value { get; private set; } 
        public MoistureSensor(string name) { Name = name; Value = 0; }
        public void Update(double newValue) => Value = newValue;
    }

    public class TankLevelSensor : ISensor
    {
        public string Name { get; private set; }
        public double Value { get; private set; } 
        public TankLevelSensor(string name) { Name = name; Value = 50; } 
        public void Update(double newValue) => Value = newValue;
    }
}