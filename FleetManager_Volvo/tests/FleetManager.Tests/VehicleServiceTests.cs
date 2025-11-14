using FleetManager.Api.DTOs;
using FleetManager.Api.Models;
using FleetManager.Api.Services;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace FleetManager.Tests
{
    public class VehicleServiceTests
    {
        [Fact]
        public async Task AddVehicle_ThenGetAll_ShouldReturnOne()
        {
            var repo = new InMemoryVehicleRepository();
            var service = new VehicleService(repo);

            var dto = new CreateVehicleDto
            {
                ChassisSeries = "S1",
                ChassisNumber = 100,
                Type = VehicleType.Car,
                Color = "Black",
                Features = new System.Collections.Generic.List<string> { "AC" }
            };

            await service.AddVehicleAsync(dto);

            var all = (await service.GetAllVehiclesAsync()).ToList();
            Assert.Single(all);
            Assert.Equal("Black", all[0].Color);
            Assert.Equal(4, all[0].NumberOfPassengers);
        }

        [Fact]
        public async Task AddVehicle_InvalidDto_ShouldThrow()
        {
            var repo = new InMemoryVehicleRepository();
            var service = new VehicleService(repo);

            var dto = new CreateVehicleDto
            {
                ChassisSeries = "",
                ChassisNumber = 0,
                Type = VehicleType.Car,
                Color = ""
            };

            await Assert.ThrowsAsync<ArgumentException>(() => service.AddVehicleAsync(dto));
        }

        [Fact]
        public async Task UpdateColor_ShouldChangeColor()
        {
            var repo = new InMemoryVehicleRepository();
            var service = new VehicleService(repo);

            var dto = new CreateVehicleDto { ChassisSeries = "AA", ChassisNumber = 11, Type = VehicleType.Truck, Color = "White" };
            await service.AddVehicleAsync(dto);

            await service.UpdateVehicleColorAsync("AA", 11, "Green");

            var v = await service.GetVehicleAsync("AA", 11);
            Assert.NotNull(v);
            Assert.Equal("Green", v!.Color);
        }
    }
}
