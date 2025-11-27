using EatCraft.api.Data;
using EatCraft.api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;

namespace EatCraft.api.Repositories.Data;


public class Repository<T> : IRepository<T> where T : class
{
    protected readonly EatCraftDbContext _context;

    public Repository(EatCraftDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(T t, CancellationToken cancellationToken)
    {
        await _context.Set<T>().AddAsync(t, cancellationToken);
    }

    public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await _context.Set<T>().ToListAsync(cancellationToken);
    }

    public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _context.Set<T>().FindAsync( id, cancellationToken);
    }

    public Task UpdateAsync(T t)
    {
        _context.Set<T>().Update(t);
        return Task.CompletedTask;
    }

    public Task DeleteAsync(T t)
    {
        _context.Set<T>().Remove(t);
        return Task.CompletedTask;
    }
}
