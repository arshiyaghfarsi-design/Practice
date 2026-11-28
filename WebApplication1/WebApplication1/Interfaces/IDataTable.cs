namespace WebApplication1.Interfaces
{
    public interface IDataTable
    {
        int Id { get; set; }
        DateTime CreatedAt { get; set; }
        bool IsDeleted { get; set; }
    }
}
