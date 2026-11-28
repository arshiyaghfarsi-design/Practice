namespace WebApplication1.Customer
{
    public class Vehicle : Datatable
    {
        public int VehicleId { get; set; }
        public string? VehivleName { get; set; }
        public string? VehicleMake { get; set; }
        public int CustomerId { get; set; }
        public Customers? Customer { get; set; }
        public List<ServiceJob>? serviceJobs { get; set; }
    }
}
