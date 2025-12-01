
namespace Core.Interface
{
    public interface IUnitOfWork
    {
        int SaveChanges();
        Task<int> SaveChangesAsync();
        Task Dispose();
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
