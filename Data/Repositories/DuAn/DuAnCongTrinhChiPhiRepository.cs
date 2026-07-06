using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IDuAnCongTrinhChiPhiRepository : IRepository<DuAnCongTrinhChiPhi>
    {
    }

    public class DuAnCongTrinhChiPhiRepository : RepositoryBase<DuAnCongTrinhChiPhi>, IDuAnCongTrinhChiPhiRepository
    {
        public DuAnCongTrinhChiPhiRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
