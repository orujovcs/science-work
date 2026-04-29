using Application.Common.Interfaces.Repositories;
using Domain.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Infrastructure.Persistence.Repositories;


public class GenericRepository(ProjectDbContext context) : IGenericRepository
{
    public async Task<TEntity> GetByIdAsync<TEntity, TKey>(TKey id) where TEntity : class
    {
        return await context.Set<TEntity>().FindAsync(id);
    }

    public IQueryable<TEntity> GetAsync<TEntity>(Expression<Func<TEntity, bool>> filter = null, bool tracking = false, string includeProperties = "") where TEntity : class
    {
        IQueryable<TEntity> query = context.Set<TEntity>();

        if (!string.IsNullOrEmpty(includeProperties))
        {
            query = query.Include(includeProperties);
        }

        if (filter != null)
        {
            query = query.Where(filter);
        }

        if (!tracking)
        {
            query = query.AsNoTracking();
        }

        return query;
    }

    public async Task AddAsync<TEntity>(TEntity entity) where TEntity : class
    {
        await context.Set<TEntity>().AddAsync(entity);
    }

    public async Task AddRangeAsync<TEntity>(IEnumerable<TEntity> entity) where TEntity : class
    {
        await context.Set<TEntity>().AddRangeAsync(entity);
    }

    public void Update<TEntity>(TEntity entity) where TEntity : class
    {
        context.Set<TEntity>().Update(entity);
    }


    //No need savechanges()
    public async Task ExecuteUpdateAsync<TEntity>(
        Expression<Func<TEntity, bool>> filter,
        Expression<Func<SetPropertyCalls<TEntity>, SetPropertyCalls<TEntity>>> setPropertyCalls) where TEntity : class
    {
        await context.Set<TEntity>()
             .Where(filter)
             .ExecuteUpdateAsync(setPropertyCalls);
    }

    public void Remove<TEntity>(TEntity entity) where TEntity : class
    {
        context.Set<TEntity>().Remove(entity);
    }
    public async Task<int> CountAsync<TEntity>(Expression<Func<TEntity, bool>> filter) where TEntity : class
    {
        return await GetAsync<TEntity>(filter).CountAsync();
    }

    public async Task<int> Commit()
    {
        return await context.SaveChangesAsync();
    }


    public async Task<TEntity> FirstOrDefaultAsync<TEntity>(Expression<Func<TEntity, bool>> filter = null, bool tracking = false, string includeProperties = "") where TEntity : class
    {
        return await GetAsync<TEntity>(filter, tracking, includeProperties).FirstOrDefaultAsync();
    }
    public async Task<TEntity> LastOrDefaultAsync<TEntity>(Expression<Func<TEntity, bool>> filter = null, bool tracking = false, string includeProperties = "") where TEntity : class
    {
        return await GetAsync<TEntity>(filter, tracking, includeProperties).LastOrDefaultAsync();
    }

    public void UpdateRangeAsync<TEntity>(IEnumerable<TEntity> entity) where TEntity : class
    {
        context.Set<TEntity>().UpdateRange(entity);
    }
}
