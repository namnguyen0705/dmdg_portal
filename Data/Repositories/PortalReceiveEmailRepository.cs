using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IReceiveEmailRepository : IRepository<PortalReceiveEmail>
    {
    }
    public class PortalReceiveEmailRepository : RepositoryBase<PortalReceiveEmail>, IReceiveEmailRepository
    {
        public PortalReceiveEmailRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
