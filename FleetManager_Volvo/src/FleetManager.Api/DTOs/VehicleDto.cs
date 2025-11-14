using FleetManager.Api.Models;

namespace FleetManager.Api.DTOs
{
    public class VehicleDto
    {
        public string ChassisSeries { get; init; } = "";
        public uint ChassisNumber { get; init; }
        public VehicleType Type { get; init; }
        public int NumberOfPassengers { get; init; }
        public string Color { get; init; } = "";
        public List<string> Features { get; init; } = new();
    }
}
