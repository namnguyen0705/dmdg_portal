using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IYeuCauThayDoiPhanMemRepository : IRepository<YeuCauThayDoiPhanMem>
    {
    }

    public class YeuCauThayDoiPhanMemRepository : RepositoryBase<YeuCauThayDoiPhanMem>, IYeuCauThayDoiPhanMemRepository
    {
        public YeuCauThayDoiPhanMemRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
