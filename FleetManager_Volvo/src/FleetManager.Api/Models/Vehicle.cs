using System.Collections.ObjectModel;

namespace FleetManager.Api.Models
{
    public class Vehicle
    {
        public ChassisId ChassisId { get; }
        public VehicleType Type { get; }
        public int NumberOfPassengers { get; private set; }
        public string Color { get; private set; }
        public IReadOnlyCollection<string> Features { get; }

        public Vehicle(ChassisId chassisId, VehicleType type, string color, IEnumerable<string>? features = null)
        {
            ChassisId = chassisId ?? throw new ArgumentNullException(nameof(chassisId));
            Type = type;
            Color = string.IsNullOrWhiteSpace(color) ? throw new ArgumentException("Color is required", nameof(color)) : color.Trim();

            NumberOfPassengers = type switch
            {
                VehicleType.Truck => 1,
                VehicleType.Bus => 42,
                VehicleType.Car => 4,
                _ => throw new ArgumentOutOfRangeException(nameof(type))
            };

            Features = new ReadOnlyCollection<string>((features ?? Enumerable.Empty<string>()).Select(f => f?.Trim() ?? string.Empty)
                .Where(f => !string.IsNullOrEmpty(f)).ToArray());
        }

        public void UpdateColor(string newColor)
        {
            if (string.IsNullOrWhiteSpace(newColor))
                throw new ArgumentException("Color must be provided", nameof(newColor));
            Color = newColor.Trim();
        }
    }
}
