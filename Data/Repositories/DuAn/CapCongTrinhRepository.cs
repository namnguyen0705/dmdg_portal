using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface ICapCongTrinhRepository : IRepository<CapCongTrinh>
    {
    }

    public class CapCongTrinhRepository : RepositoryBase<CapCongTrinh>, ICapCongTrinhRepository
    {
        public CapCongTrinhRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}