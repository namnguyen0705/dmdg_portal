using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.SqlServer;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface ISystemLogRepository : IRepository<SystemLog>
    {
        int LuongTruyCap(DateTime tuNgay, DateTime denNgay);
    }

    public class SystemLogRepository : RepositoryBase<SystemLog>, ISystemLogRepository
    {
        public SystemLogRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public int LuongTruyCap(DateTime tuNgay, DateTime denNgay)
        {
            var query = DbContext.SystemLogs.Where(x => x.CreatedDate > tuNgay && x.CreatedDate < denNgay);
            return query.GroupBy(x => x.IdAddress, x => DbFunctions.TruncateTime(x.CreatedDate)).Count();
        }
    }
}
