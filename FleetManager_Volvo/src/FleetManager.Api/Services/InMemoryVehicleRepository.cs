using FleetManager.Api.Interfaces;
using FleetManager.Api.Models;
using System.Collections.Concurrent;

namespace FleetManager.Api.Services
{
    public class InMemoryVehicleRepository : IVehicleRepository
    {
        private readonly ConcurrentDictionary<string, Vehicle> _store = new();

        public Task AddAsync(Vehicle vehicle)
        {
            var key = vehicle.ChassisId.ToString().ToUpperInvariant();
            if (!_store.TryAdd(key, vehicle))
                throw new InvalidOperationException($"Vehicle with chassis id '{vehicle.ChassisId}' already exists.");

            return Task.CompletedTask;
        }

        public Task<IEnumerable<Vehicle>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Vehicle>>(_store.Values.ToArray());
        }

        public Task<Vehicle?> GetByChassisAsync(ChassisId chassisId)
        {
            _store.TryGetValue(chassisId.ToString().ToUpperInvariant(), out var vehicle);
            return Task.FromResult(vehicle);
        }

        public Task UpdateAsync(Vehicle vehicle)
        {
            var key = vehicle.ChassisId.ToString().ToUpperInvariant();
            if (!_store.ContainsKey(key))
                throw new KeyNotFoundException($"Vehicle with chassis id '{vehicle.ChassisId}' not found.");

            _store[key] = vehicle;
            return Task.CompletedTask;
        }
    }
}
