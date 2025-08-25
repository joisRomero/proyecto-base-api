namespace Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IClienteRepository Cliente { get; }
        IGenericRepository<T> Repository<T>() where T : class, new();
        Task<int> SaveAsync();
    }
}
