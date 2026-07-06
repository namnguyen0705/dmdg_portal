using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IGiaiDoanDuAnRepository : IRepository<GiaiDoanDuAn>
    {
    }

    public class GiaiDoanDuAnRepository : RepositoryBase<GiaiDoanDuAn>, IGiaiDoanDuAnRepository
    {
        public GiaiDoanDuAnRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}