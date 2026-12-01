using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication1.Models;
using WebApplication1.Controllers;
using WebApplication1.Customer;
using System.Net.Cache;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        public List<Customers>? Customers { get; set; }
        public List<Vehicle>? Vehicles { get; set; }
        public List<ServiceJob>? ServiceJobs { get; set; }

        private void GenerataData()
        {
            Customers = new List<Customers>
    {
        new Customers { Id = 1, CustomerFirstName = "Arshiya Khan",  Email = "arshiya@example.com", Dob = new DateTime(1984, 6, 2) },
        new Customers { Id = 2, CustomerFirstName = "Marco Rossi",   Email = "marco@example.com",   Dob = new DateTime(1991, 11, 15) },
        new Customers { Id = 3, CustomerFirstName = "Jenny Park",    Email = "jenny@example.com",   Dob = new DateTime(2001, 3, 28) },
        new Customers { Id = 4, CustomerFirstName = "David Alvarez", Email = "david@example.com" }
    };
            Vehicles = new List<Vehicle>
    {
        new Vehicle { Id = 1, CustomerId = 1, VehicleMake = "BMW",        VehivleModel = "M3",       VehivleYear = 2022, CreatedAt = DateTime.Now },
        new Vehicle { Id = 2, CustomerId = 1, VehicleMake = "Audi",       VehivleModel = "RS3",      VehivleYear = 2028, CreatedAt = DateTime.Now }, // future year                                                                                                                                        
        new Vehicle { Id = 3, CustomerId = 2, VehicleMake = "Volkswagen", VehivleModel = "Golf GTI", VehivleYear = 2019, CreatedAt = DateTime.Now },
        new Vehicle { Id = 4, CustomerId = 3, VehicleMake = "Subaru",     VehivleModel = "WRX STI",  VehivleYear = 2017, CreatedAt = DateTime.Now },
        new Vehicle { Id = 5, CustomerId = 3, VehicleMake = "Ford",       VehivleModel = "Mustang",  VehivleYear = 2024, CreatedAt = DateTime.Now, IsDeleted = true }
    };
            ServiceJobs = new List<ServiceJob>
    {
        new ServiceJob { Id = 1, VehicleId = 1, ServiceStatus = Status.Finished,   HourlyRate = 125.00m, CreatedAt = DateTime.Now.AddDays(-10) },
        new ServiceJob { Id = 2, VehicleId = 1, ServiceStatus = Status.Paid,       HourlyRate = 125.00m, CreatedAt = DateTime.Now.AddDays(-30) },
        new ServiceJob { Id = 3, VehicleId = 2, ServiceStatus = Status.NotStarted, HourlyRate = 150.00m, CreatedAt = DateTime.Now },
        new ServiceJob { Id = 4, VehicleId = 3, ServiceStatus = Status.InProgress, HourlyRate = 95.50m,  CreatedAt = DateTime.Now.AddDays(-2) },
        new ServiceJob { Id = 5, VehicleId = 3, ServiceStatus = Status.Blocked,    HourlyRate = 95.50m,  CreatedAt = DateTime.Now.AddDays(-1) },
        new ServiceJob { Id = 6, VehicleId = 4, ServiceStatus = Status.Ready,      HourlyRate = 110.00m, CreatedAt = DateTime.Now.AddDays(-5) },
        new ServiceJob { Id = 7, VehicleId = 4, ServiceStatus = Status.Started,    HourlyRate = 110.00m, CreatedAt = DateTime.Now }
    };
        }

        public IActionResult Index()
        {
            GenerataData();

            var vehicleYear = Vehicles.Where(x => x.VehivleYear < 2024);
            var customerAge = Customers.Where(x => x.Age > 18);
            var customerHasVehivle = Customers.Where(x => x.Vehicles.Count() > 0);
            var vehicleHasServiceJob = Vehicles.Where(x => x.serviceJobs.Count() > 0);
            var vehicleSericeStatus = ServiceJobs.Where(x => x.ServiceStatus == Status.Finished);
            var selectValuesOfServiceJob = ServiceJobs.Select(x => new { x.Id, x.ServiceStatus });
            var selectVehicles = Vehicles.Skip(15).Take(25);

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
