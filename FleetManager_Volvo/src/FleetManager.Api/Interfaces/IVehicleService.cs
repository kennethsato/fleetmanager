using FleetManager.Api.DTOs;
using FleetManager.Api.Models;

namespace FleetManager.Api.Interfaces
{
    public interface IVehicleService
    {
        Task AddVehicleAsync(CreateVehicleDto dto);
        Task<IEnumerable<VehicleDto>> GetAllVehiclesAsync();
        Task<VehicleDto?> GetVehicleAsync(string chassisSeries, uint chassisNumber);
        Task UpdateVehicleColorAsync(string chassisSeries, uint chassisNumber, string newColor);
    }
}
