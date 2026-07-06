using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IFolderRepository : IRepository<PortalFolder>
    {
    }

    public class PortalFolderRepository : RepositoryBase<PortalFolder>, IFolderRepository
    {
        public PortalFolderRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
