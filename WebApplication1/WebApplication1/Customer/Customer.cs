namespace WebApplication1.Customer
{
    public class Customer
    {
        public int Id { get; set; }
        public string? CustomerFirstName { get; set; }
        public string? CustomerLastName { get; set; }
        public List<Vehicle>? Vehicles { get; set; }
    }
}
