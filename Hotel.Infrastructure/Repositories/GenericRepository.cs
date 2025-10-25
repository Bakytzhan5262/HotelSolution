using System.Linq.Expressions;
using Hotel.Core.Interfaces;
using Hotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly AppDbContext _ctx;
    private readonly DbSet<T> _set;

    public GenericRepository(AppDbContext ctx)
    {
        _ctx = ctx;
        _set = _ctx.Set<T>();
    }

    public async Task<T?> GetByIdAsync(int id) => await _set.FindAsync(id);

    public async Task<IReadOnlyList<T>> ListAsync(Expression<Func<T,bool>>? filter = null)
    {
        IQueryable<T> q = _set.AsNoTracking();
        if (filter != null) q = q.Where(filter);
        return await q.ToListAsync();
    }

    public async Task<T> AddAsync(T entity)
    {
        await _set.AddAsync(entity);
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _set.Update(entity);
        await Task.CompletedTask;
    }

    public async Task DeleteAsync(T entity)
    {
        _set.Remove(entity);
        await Task.CompletedTask;
    }

    public async Task<bool> SaveChangesAsync() => (await _ctx.SaveChangesAsync()) > 0;
}
