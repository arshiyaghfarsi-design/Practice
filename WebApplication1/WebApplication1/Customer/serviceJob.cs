namespace WebApplication1.Customer
{
    public class serviceJob
    {
        public int Id { get; set; }
        public int VehicleId { get; set; }
        public Status servicesStatus { get; set; }
        public Vehicle? Vehicle { get; set; }
    }
}
