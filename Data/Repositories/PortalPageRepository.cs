using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IPageRepository : IRepository<PortalPage>
    {
    }

    public class PortalPageRepository : RepositoryBase<PortalPage>, IPageRepository
    {
        public PortalPageRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
