using Data.Infrastructure;
using Data.Models;
using System.Linq;

namespace Data.Repositories
{
    public interface IThongBaoUserRepository : IRepository<ThongBaoUser>
    {
        int CountThongBaoUser(int tbId);
    }
    public class ThongBaoUserRepository : RepositoryBase<ThongBaoUser>, IThongBaoUserRepository
    {
        public ThongBaoUserRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }

        public int CountThongBaoUser(int tbId)
        {
            var query = (from tb in DbContext.ThongBaoUsers
                         where tb.ThongBaoId == tbId
                         select tb).Count();
            return query;
        }

    }
}
