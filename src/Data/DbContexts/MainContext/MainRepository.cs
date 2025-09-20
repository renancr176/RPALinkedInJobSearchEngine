using Core.Data;
using Core.DomainObjects;

namespace Data.DbContexts.MainContext;

public class MainRepository<TEntity> : Repository<MainDbContext, TEntity>
    where TEntity : Entity
{
    public MainRepository(MainDbContext context) : base(context)
    {
    }
}

public class MainRepositoryIntId<TEntity> : RepositoryIntId<MainDbContext, TEntity>
    where TEntity : EntityIntId
{
    public MainRepositoryIntId(MainDbContext context) : base(context)
    {
    }
}