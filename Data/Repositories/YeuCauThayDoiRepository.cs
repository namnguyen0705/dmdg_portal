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
    public interface IYeuCauThayDoiRepository : IRepository<YeuCauThayDoi>
    {
        YeuCauThayDoi GetById(int id);
    }

    public class YeuCauThayDoiRepository : RepositoryBase<YeuCauThayDoi>, IYeuCauThayDoiRepository
    {
        public YeuCauThayDoiRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public YeuCauThayDoi GetById(int id)
        {
            var query = DbContext.YeuCauThayDois.Where(x => x.Id == id)
                .IncludeOptimized(z => z.AppUser);
            return query.SingleOrDefault();
        }
    }
}
