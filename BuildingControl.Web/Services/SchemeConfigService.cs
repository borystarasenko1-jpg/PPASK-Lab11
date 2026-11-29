using BuildingControl.Web.Models;

namespace BuildingControl.Web.Services
{
    public sealed class SchemeConfigService
    {
        private readonly List<SensorView> _sensors = new()
        {
            new SensorView { Name = "Температура (TE-1)", Topic = "building/1/sensors/temperature", Unit = "°C", X = 35, Y = 120, Max = 20 },
            new SensorView { Name = "Вологість (ME-1)", Topic = "building/1/sensors/humidity", Unit = "%", X = 345, Y = 120, Max = 65 },
            new SensorView { Name = "Рух (MS-1)", Topic = "building/1/sensors/motion", Unit = "", X = 655, Y = 120, Max = 1 }
        };

        public bool UpdateMax(string topic, int max)
        {
            foreach (SensorView sensor in _sensors)
            {
                if (sensor.Topic == topic)
                {
                    sensor.Max = max;
                    return true;
                }
            }
            return false;
        }

        public IReadOnlyList<SensorView> GetSensors()
        {
            return _sensors;
        }
    }
}
