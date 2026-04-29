using Domain.CommonEntities;
using Domain.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using System.Linq.Expressions;
using System.Reflection;

namespace Domain.Contexts;

public partial class ProjectDbContext : DbContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private static readonly MethodInfo? ConfigureGlobalFiltersMethodInfo = typeof(ProjectDbContext)
    .GetMethod(nameof(ConfigureGlobalFilters), BindingFlags.Instance | BindingFlags.NonPublic);

    public Guid? UserId => _httpContextAccessor.HttpContext?.Items["user_id"]?.ToString() is string userIdStr
                          && Guid.TryParse(userIdStr, out var uid) ? uid : null;

    public ProjectDbContext(DbContextOptions<ProjectDbContext> options, IHttpContextAccessor? httpContextAccessor = null)
        : base(options)
    {
        _httpContextAccessor = httpContextAccessor ?? new HttpContextAccessor();
    }


    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    //TODO


    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = new())
    {
        Console.WriteLine("SaveChanges Called !");
        foreach (var entry in ChangeTracker.Entries<IAudited>())
        {
            Console.WriteLine($"Entity type: {entry.Entity.GetType().Name} — State: {entry.State}");
            switch (entry.State)
            {
                case EntityState.Added:
                    SetCreationAuditProperties(entry);
                    break;
                case EntityState.Modified:
                    SetModificationAuditProperties(entry);
                    break;
                case EntityState.Deleted:
                    CancelDeletionForSoftDelete(entry);
                    SetDeletionAuditProperties(entry);
                    break;
            }
        }

        int result = await base.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        base.OnModelCreating(modelBuilder);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            ConfigureGlobalFiltersMethodInfo?
                .MakeGenericMethod(entityType.ClrType)
                .Invoke(this, [modelBuilder, entityType]);
        }
    }
    //partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    #region Configure Global Filters

    protected void ConfigureGlobalFilters<TEntity>(ModelBuilder modelBuilder, IMutableEntityType entityType) where TEntity : class
    {
        if (!ShouldFilterEntity<TEntity>(entityType))
            return;

        var filterExpression = CreateFilterExpression<TEntity>();
        if (filterExpression != null)
        {
            modelBuilder.Entity<TEntity>().HasQueryFilter(filterExpression);
        }
    }

    protected virtual bool ShouldFilterEntity<TEntity>(IMutableEntityType entityType) where TEntity : class
    {
        if (typeof(ISoftDelete).IsAssignableFrom(typeof(TEntity)))
        {
            return true;
        }

        return false;
    }

    protected virtual Expression<Func<TEntity, bool>>? CreateFilterExpression<TEntity>() where TEntity : class
    {
        Expression<Func<TEntity, bool>>? expression = null;

        if (typeof(ISoftDelete).IsAssignableFrom(typeof(TEntity)))
        {
            Expression<Func<TEntity, bool>> softDeleteFilter = e => !((ISoftDelete)e).IsDeleted;
            expression = softDeleteFilter;
        }

        return expression;
    }

    #endregion


    #region Configure Audit Properties

    protected virtual void SetCreationAuditProperties(EntityEntry entry)
    {
        if (entry.Entity is not IHasCreationTime hasCreationTimeEntity)
            return;

        if (hasCreationTimeEntity.CreatedDate == default)
        {
            hasCreationTimeEntity.CreatedDate = DateTime.Now;
        }

        if (entry.Entity is not ICreationAudited creationAuditedEntity)
            return;

        if (creationAuditedEntity.CreatedUserId != null)
        {
            //CreatedUserId is already set
            return;
        }

        creationAuditedEntity.CreatedUserId = UserId; //TODO hell axtarılır
    }

    protected virtual void SetModificationAuditProperties(EntityEntry entry)
    {
        if (entry.Entity is not IHasModificationTime hasModificationTimeEntity)
            return;

        hasModificationTimeEntity.LastModifiedDate ??= DateTime.Now;

        if (entry.Entity is not IModificationAudited modificationAuditedEntity)
            return;

        if (modificationAuditedEntity.LastModifiedUserId != null)
        {
            //LastModifiedUserId is already set
            return;
        }

        modificationAuditedEntity.LastModifiedUserId = UserId;
    }

    protected virtual void SetDeletionAuditProperties(EntityEntry entry)
    {
        if (entry.Entity is not IHasDeletionTime hasDeletionTimeEntity)
            return;

        hasDeletionTimeEntity.DeletedDate ??= DateTime.Now;

        if (entry.Entity is not IDeletionAudited deletionAuditedEntity)
            return;

        deletionAuditedEntity.DeletedUserId = UserId;
        deletionAuditedEntity.DeletedDate = DateTime.Now;
    }

    protected virtual void CancelDeletionForSoftDelete(EntityEntry entry)
    {
        if (entry.Entity is not ISoftDelete)
            return;

        entry.Reload();
        entry.State = EntityState.Modified;
        ((ISoftDelete)entry.Entity).IsDeleted = true;
    }

    #endregion
}
