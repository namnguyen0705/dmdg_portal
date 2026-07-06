using Data.Infrastructure;
using Data.Models;
using System.Collections.Generic;
using System.Linq;
using Z.EntityFramework.Plus;

namespace Data.Repositories
{
    public interface IDanhMucHuongDanRepository : IRepository<PortalDanhMucHuongDan>
    {
        IEnumerable<PortalDanhMucHuongDan> GetMenu();
    }

    public class DanhMucHuongDanRepository : RepositoryBase<PortalDanhMucHuongDan>, IDanhMucHuongDanRepository
    {
        public DanhMucHuongDanRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public IEnumerable<PortalDanhMucHuongDan> GetMenu()
        {
            var query = DbContext.DanhMucHuongDans.Where(x => !x.Delete && x.Status)
                .IncludeOptimized(z => z.HuongDans.Where(a => !a.Delete && a.Status).OrderBy(a=>a.DisplayOrder));
            return query.OrderBy(x=>x.DisplayOrder);
        }
    }
}
