using Core.Application.Repositories;
using Core.Application.Repositories.IUnitOfWork;
using Core.Infraestructure.Repositories;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Collections;

public class UnitOfWork : IUnitOfWork
{
    private readonly DbContext _context;

    private Hashtable? _repositories;

    public UnitOfWork(DbContext context)
    {
        _context = context;
    }

    public IGenericRepository<T> Repository<T>() where T : class
    {
        _repositories ??= new Hashtable();

        var type = typeof(T).Name;

        if (!_repositories.ContainsKey(type))
        {
            var RepositoryType = typeof(GenericRepository<>);

            var RepositoryInstance = Activator.CreateInstance(RepositoryType.MakeGenericType(typeof(T)), _context);
            _repositories.Add(type, RepositoryInstance);
        }

        return (GenericRepository<T>)_repositories[type]!;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}