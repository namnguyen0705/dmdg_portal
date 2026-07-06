using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface ILoaiCongTrinhRepository : IRepository<LoaiCongTrinh>
    {
    }

    public class LoaiCongTrinhRepository : RepositoryBase<LoaiCongTrinh>, ILoaiCongTrinhRepository
    {
        public LoaiCongTrinhRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}