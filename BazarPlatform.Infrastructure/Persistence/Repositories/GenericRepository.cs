using System.Linq.Expressions;
using BazarPlatform.Application.Interfaces.Persistence;
using BazarPlatform.Core.Common;
using Microsoft.EntityFrameworkCore;

namespace BazarPlatform.Infrastructure.Persistence.Repositories;

public class GenericRepository<T>(AppDbContext context) : IGenericRepository<T>
    where T : BaseEntity<Guid>
{
    protected readonly AppDbContext DbContext = context;
    private readonly DbSet<T> _dbSet = context.Set<T>();


    public async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FirstOrDefaultAsync(e => e.Id == id,  cancellationToken);
    }

    public async Task<IReadOnlyList<T?>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<T?>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AsNoTracking().Where(predicate).ToListAsync(cancellationToken);
    }

    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    public void UpdateAsync(T entity)
    {
        _dbSet.Update(entity);
    }

    public void DeleteAsync(T entity)
    {
       entity.IsDeleted =  true;
       entity.DeletedAt =  DateTime.UtcNow;
       _dbSet.Update(entity);
    }
}