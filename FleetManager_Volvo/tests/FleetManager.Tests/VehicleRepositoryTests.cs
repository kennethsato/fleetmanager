using FleetManager.Api.Models;
using FleetManager.Api.Services;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using System.Collections.Generic;

namespace FleetManager.Tests
{
    public class VehicleRepositoryTests
    {
        [Fact]
        public async Task AddAndGetVehicle_ShouldWork()
        {
            var repo = new InMemoryVehicleRepository();
            var chassis = new ChassisId("S1", 1);
            var vehicle = new Vehicle(chassis, VehicleType.Car, "Red");

            await repo.AddAsync(vehicle);
            var fetched = await repo.GetByChassisAsync(chassis);
            Assert.NotNull(fetched);
            Assert.Equal("Red", fetched!.Color);
            Assert.Equal(4, fetched.NumberOfPassengers);
        }

        [Fact]
        public async Task AddSameChassisTwice_ShouldThrow()
        {
            var repo = new InMemoryVehicleRepository();
            var chassis = new ChassisId("S1", 2);
            var v1 = new Vehicle(chassis, VehicleType.Bus, "Blue");
            await repo.AddAsync(v1);

            var v2 = new Vehicle(chassis, VehicleType.Bus, "Green");
            await Assert.ThrowsAsync<InvalidOperationException>(() => repo.AddAsync(v2));
        }

        [Fact]
        public async Task UpdateNonExistent_ShouldThrow()
        {
            var repo = new InMemoryVehicleRepository();
            var chassis = new ChassisId("S1", 10);
            var v = new Vehicle(chassis, VehicleType.Truck, "Yellow");

            await Assert.ThrowsAsync<KeyNotFoundException>(() => repo.UpdateAsync(v));
        }
    }
}
