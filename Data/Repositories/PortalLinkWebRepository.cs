using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface ILinkWebRepository : IRepository<PortalLinkWeb>
    {
    }

    public class LinkWebRepository : RepositoryBase<PortalLinkWeb>, ILinkWebRepository
    {
        public LinkWebRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
