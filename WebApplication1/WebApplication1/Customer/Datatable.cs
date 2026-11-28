using WebApplication1.Interfaces;

namespace WebApplication1.Customer
{
    public class Datatable : IDataTable
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
