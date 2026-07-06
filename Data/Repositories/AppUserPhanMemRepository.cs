using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IAppUserPhanMemRepository : IRepository<AppUserPhanMem>
    {
    }

    public class AppUserPhanMemRepository : RepositoryBase<AppUserPhanMem>, IAppUserPhanMemRepository
    {
        public AppUserPhanMemRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
