using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IContactDetailRepository : IRepository<PortalContactDetail>
    {
    }

    public class ContactDetailRepository : RepositoryBase<PortalContactDetail>, IContactDetailRepository
    {
        public ContactDetailRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
