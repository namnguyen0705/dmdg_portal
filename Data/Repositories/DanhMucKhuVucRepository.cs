using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IDanhMucKhuVucRepository : IRepository<DanhMucKhuVuc>
    {
    }

    public class DanhMucKhuVucRepository : RepositoryBase<DanhMucKhuVuc>, IDanhMucKhuVucRepository
    {
        public DanhMucKhuVucRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
