using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface ITagRepository : IRepository<PortalTag>
    {
    }

    public class PortalTagRepository : RepositoryBase<PortalTag>, ITagRepository
    {
        public PortalTagRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
