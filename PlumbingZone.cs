using System.Collections.Generic;

namespace ModularPlumbingSystem
{
    public class PlumbingZone
    {
        public string ZoneName { get; private set; }
        public List<ISensor> Sensors { get; private set; }
        public WaterValve MainZoneValve {get; private set; }

        public PlumbingZone(string zoneName, WaterValve mainValve)
        {
            ZoneName = zoneName;
            MainZoneValve = mainValve;
            Sensors = new List<ISensor>();
        }
        public void AddSensor(ISensor sensor) => Sensors.Add(sensor);

        // The compartment checks its own internal parts
        public bool IsZoneSafe(double maxFlowAllowed)
        {
            foreach (var sensor in Sensors)
            {
                if (sensor is FlowSensor && sensor.Value > maxFlowAllowed) return false;
                if (sensor is MoistureSensor && sensor.Value == 1) return false;
            }
            return true;
        }
        public void IsolateZone()
        {
            MainZoneValve.Close();
        }
    }
}