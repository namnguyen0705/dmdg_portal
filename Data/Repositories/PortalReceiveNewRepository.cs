using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IReceiveNewRepository : IRepository<PortalReceiveNew>
    {
    }
    public class PortalReceiveNewRepository : RepositoryBase<PortalReceiveNew>, IReceiveNewRepository
    {
        public PortalReceiveNewRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
