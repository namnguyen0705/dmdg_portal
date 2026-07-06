using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IDanhMucTinhRepository : IRepository<Dc_dmTinh>
    {
    }

    public class DanhMucTinhRepository : RepositoryBase<Dc_dmTinh>, IDanhMucTinhRepository
    {
        public DanhMucTinhRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
