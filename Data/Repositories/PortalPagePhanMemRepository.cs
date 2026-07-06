using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface IPagePhanMemRepository : IRepository<PortalPagePhanMem>
    {
    }

    public class PortalPagePhanMemRepository : RepositoryBase<PortalPagePhanMem>, IPagePhanMemRepository
    {
        public PortalPagePhanMemRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
