using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Infrastructure;
using Data.Models.DienDan;
using Z.EntityFramework.Plus;

namespace Data.Repositories.DienDan
{
    public interface IDienDanNhomChuDeRepository : IRepository<DienDanNhomChuDe>
    {
        IEnumerable<DienDanNhomChuDe> GetViewAll();
    }

    public class DienDanNhomChuDeRepository : RepositoryBase<DienDanNhomChuDe>, IDienDanNhomChuDeRepository
    {
        public DienDanNhomChuDeRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public IEnumerable<DienDanNhomChuDe> GetViewAll()
        {
            var query = DbContext.DienDanNhomChuDes.Where(x => !x.Delete && x.Status)
                .IncludeOptimized(z => z.ChuDes.Where(a => !a.Delete && a.Status).OrderBy(b => b.SoThuTu))
                .IncludeOptimized(z => z.ChuDes.Where(a => !a.Delete && a.Status).OrderBy(b => b.SoThuTu).Select(c => c.BaiViets.Where(cc => cc.PheDuyet == 2).OrderByDescending(e => e.UpdatedDate).FirstOrDefault()))
                .IncludeOptimized(z => z.ChuDes.Where(a => !a.Delete && a.Status).OrderBy(b => b.SoThuTu).Select(c => c.BaiViets.Where(cc => cc.PheDuyet == 2).OrderByDescending(e => e.UpdatedDate).FirstOrDefault().TaiKhoanTao));
            return query;
        }
    }
}
