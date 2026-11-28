using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication1.Models;
using WebApplication1.Controllers;
using WebApplication1.Customer;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();

            var vehicle = new Vehicle();
            vehicle.VehicleId = 1;
            vehicle.VehicleMake = "BMW";
            vehicle.VehivleName = "M3";
            var customer = new Customers();
            customer.CustomerFirstName = "User1";
            customer.CustomerLastName = "User1 Last Name";
            var ServiceJob = new ServiceJob();
            ServiceJob.Id = 1;
            ServiceJob.ServiceStatus = Status.Finished;   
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
