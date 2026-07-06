using Data.Infrastructure;
using Data.Models;
using System.Collections.Generic;
using System.Linq;

namespace Data.Repositories
{
    public interface IGTTCategoryRepository : IRepository<PortalGTTCategory>
    {
    }

    public class PortalGTTCategoryRepository : RepositoryBase<PortalGTTCategory>, IGTTCategoryRepository
    {
        public PortalGTTCategoryRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
