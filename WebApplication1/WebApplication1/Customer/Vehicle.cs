namespace WebApplication1.Customer
{
    public class Vehicle
    {
        public int VehicleId { get; set; }
        public string? VehivleName { get; set; }
        public string? VehicleMake { get; set; }
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }
        public List<serviceJob>? serviceJobs { get; set; }
    }
}
