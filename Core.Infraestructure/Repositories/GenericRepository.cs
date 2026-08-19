using Core.Application.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly DbContext _dbContext;
    protected readonly DbSet<T> _set;

    public GenericRepository(DbContext dbcontext)
    {
        _dbContext = dbcontext;
        _set = _dbContext.Set<T>();
    }

    public async Task AddAsync(T entity)
    {
        await _set.AddAsync(entity);
    }

    public async Task AddRangeAsync(IEnumerable<T> items)
    {
        await _set.AddRangeAsync(items);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null) 
        { 
            _set.Remove(entity);
        }
    }
    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
       return await _set.AsNoTracking().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _set.FindAsync(id);
    }

    public Task UpdateAsync(T entity)
    {
        _set.Update(entity);
        return Task.CompletedTask;  
    }
}
