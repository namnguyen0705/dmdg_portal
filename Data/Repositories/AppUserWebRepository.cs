using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface IAppUserWebRepository : IRepository<AppUserWeb>
    {
    }

    public class AppUserWebRepository : RepositoryBase<AppUserWeb>, IAppUserWebRepository
    {
        public AppUserWebRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
