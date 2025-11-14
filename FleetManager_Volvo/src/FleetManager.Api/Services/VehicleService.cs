using FleetManager.Api.DTOs;
using FleetManager.Api.Interfaces;
using FleetManager.Api.Models;

namespace FleetManager.Api.Services
{
    public class VehicleService : IVehicleService
    {
        private readonly IVehicleRepository _repository;

        public VehicleService(IVehicleRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public async Task AddVehicleAsync(CreateVehicleDto dto)
        {
            ValidateCreateDto(dto);
            var chassis = new ChassisId(dto.ChassisSeries, dto.ChassisNumber);
            if (await _repository.GetByChassisAsync(chassis) != null)
                throw new InvalidOperationException($"Vehicle with chassis {chassis} already exists.");

            var vehicle = new Vehicle(chassis, dto.Type, dto.Color, dto.Features);
            await _repository.AddAsync(vehicle);
        }

        public async Task<IEnumerable<FleetManager.Api.DTOs.VehicleDto>> GetAllVehiclesAsync()
        {
            var all = await _repository.GetAllAsync();
            return all.Select(MapToDto);
        }

        public async Task<FleetManager.Api.DTOs.VehicleDto?> GetVehicleAsync(string chassisSeries, uint chassisNumber)
        {
            var chassis = new ChassisId(chassisSeries, chassisNumber);
            var v = await _repository.GetByChassisAsync(chassis);
            return v is null ? null : MapToDto(v);
        }

        public async Task UpdateVehicleColorAsync(string chassisSeries, uint chassisNumber, string newColor)
        {
            if (string.IsNullOrWhiteSpace(newColor))
                throw new ArgumentException("New color must be provided", nameof(newColor));

            var chassis = new ChassisId(chassisSeries, chassisNumber);
            var v = await _repository.GetByChassisAsync(chassis);
            if (v is null)
                throw new KeyNotFoundException($"Vehicle with chassis {chassis} not found.");

            v.UpdateColor(newColor);
            await _repository.UpdateAsync(v);
        }

        private static FleetManager.Api.DTOs.VehicleDto MapToDto(Models.Vehicle v) =>
            new FleetManager.Api.DTOs.VehicleDto
            {
                ChassisSeries = v.ChassisId.Series,
                ChassisNumber = v.ChassisId.Number,
                Type = v.Type,
                NumberOfPassengers = v.NumberOfPassengers,
                Color = v.Color,
                Features = v.Features.ToList()
            };

        private static void ValidateCreateDto(CreateVehicleDto dto)
        {
            if (dto == null) throw new ArgumentNullException(nameof(dto));
            if (string.IsNullOrWhiteSpace(dto.ChassisSeries))
                throw new ArgumentException("Chassis series is required");
            if (dto.ChassisNumber == 0)
                throw new ArgumentException("Chassis number must be > 0");
            if (string.IsNullOrWhiteSpace(dto.Color))
                throw new ArgumentException("Color is required");
        }
    }
}
