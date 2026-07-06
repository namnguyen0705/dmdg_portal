using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IPortalCoQuanLoaiRepository : IRepository<PortalCoQuanLoai>
    {
    }

    public class PortalCoQuanLoaiRepository : RepositoryBase<PortalCoQuanLoai>, IPortalCoQuanLoaiRepository
    {
        public PortalCoQuanLoaiRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
