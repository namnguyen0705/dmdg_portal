using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Infrastructure;
using Data.Models;
using Z.EntityFramework.Plus;

namespace Data.Repositories
{
    public interface ICauHinhSiteRepository : IRepository<CauHinhSite>
    {
        
    }

    public class CauHinhSiteRepository : RepositoryBase<CauHinhSite>, ICauHinhSiteRepository
    {
        public CauHinhSiteRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

    }
}
