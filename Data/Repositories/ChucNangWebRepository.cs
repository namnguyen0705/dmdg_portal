using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IChucNangWebRepository : IRepository<ChucNangWeb>
    {
    }

    public class ChucNangWebRepository : RepositoryBase<ChucNangWeb>, IChucNangWebRepository
    {
        public ChucNangWebRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
