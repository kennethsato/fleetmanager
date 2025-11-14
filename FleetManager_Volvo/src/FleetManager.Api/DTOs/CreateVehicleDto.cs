using FleetManager.Api.Models;
using System.Text.Json.Serialization;

namespace FleetManager.Api.DTOs
{
    public class CreateVehicleDto
    {
        public string ChassisSeries { get; set; } = "";
        public uint ChassisNumber { get; set; }
        [JsonConverter(typeof(JsonStringEnumConverter))]
        public VehicleType Type { get; set; }
        public string Color { get; set; } = "";
        public List<string>? Features { get; set; }
    }
}
