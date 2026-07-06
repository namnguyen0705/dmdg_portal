using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IContactRepository : IRepository<PortalContact>
    {
    }

    public class ContactRepository : RepositoryBase<PortalContact>, IContactRepository
    {
        public ContactRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
