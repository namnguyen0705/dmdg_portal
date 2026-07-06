using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IPostTagRepository : IRepository<PortalPostTag>
    {
    }

    public class PortalPostTagRepository : RepositoryBase<PortalPostTag>, IPostTagRepository
    {
        public PortalPostTagRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
