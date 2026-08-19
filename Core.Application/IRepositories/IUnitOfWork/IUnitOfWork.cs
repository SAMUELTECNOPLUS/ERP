using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Repositories.IUnitOfWork;
public interface IUnitOfWork : IDisposable
{
    IGenericRepository<T> Repository<T>()  where T : class;
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
