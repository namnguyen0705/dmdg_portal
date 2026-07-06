using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface INhomCongTrinhRepository : IRepository<NhomCongTrinh>
    {
    }

    public class NhomCongTrinhRepository : RepositoryBase<NhomCongTrinh>, INhomCongTrinhRepository
    {
        public NhomCongTrinhRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}