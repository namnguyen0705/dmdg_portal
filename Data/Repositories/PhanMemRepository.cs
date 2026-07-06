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
    public interface IPhanMemRepository : IRepository<PhanMem>
    {
        IEnumerable<PhanMem> GetByUser(string idUser);
        IEnumerable<PhanMem> GetByYeuCau(int idYeuCau);
    }

    public class PhanMemRepository : RepositoryBase<PhanMem>, IPhanMemRepository
    {
        public PhanMemRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public IEnumerable<PhanMem> GetByUser(string idUser)
        {
            var query = DbContext.PhanMems.Where(x => x.Status && !x.Delete)
                .IncludeOptimized(z => z.AppUserPhanMems.Where(a => a.IdUser == idUser));
            return query;
        }

        public IEnumerable<PhanMem> GetByYeuCau(int idYeuCau)
        {
            var query = DbContext.PhanMems.Where(x => x.Status && !x.Delete)
                .IncludeOptimized(z => z.YeuCauThayDoiPhanMems.Where(a => a.IdYeuCau == idYeuCau));
            return query;
        }
    }
}
