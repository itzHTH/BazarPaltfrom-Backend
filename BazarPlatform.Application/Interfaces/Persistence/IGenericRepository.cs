using System.Linq.Expressions;
using BazarPlatform.Core.Common;

namespace BazarPlatform.Application.Interfaces.Persistence;

public interface IGenericRepository<T> where T : BaseEntity<Guid>
{
    Task<T?> GetByIdAsync(Guid id,  CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T?>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<T?>> FindAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);
    
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
    void UpdateAsync(T entity);
    void DeleteAsync(T entity);
}