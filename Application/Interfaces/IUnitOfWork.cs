namespace Application.Interfaces
{
    public interface IUnitOfWork
    {
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
        IRepository<T> Repository<T>() where T : class;
    }
}
