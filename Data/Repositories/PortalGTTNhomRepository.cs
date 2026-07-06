using Data.Infrastructure;
using Data.Models;
using System.Collections.Generic;
using System.Linq;

namespace Data.Repositories
{
    public interface IPortalGTTNhomRepository : IRepository<PortalGTTNhom>
    {
    }

    public class PortalGTTNhomRepository : RepositoryBase<PortalGTTNhom>, IPortalGTTNhomRepository
    {
        public PortalGTTNhomRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
