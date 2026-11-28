using WebApplication1.Interfaces;

namespace WebApplication1.Customer
{
    public class Customers
    {
        public int Id { get; set; }
        public string? CustomerFirstName { get; set; }
        public string? CustomerLastName { get; set; }
        public List<Vehicle>? Vehicles { get; set; }
    }
}
