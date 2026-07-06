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
    public interface IDienDanBinhLuanRepository : IRepository<DienDanBinhLuan>
    {
        IEnumerable<DienDanBinhLuan> GetByBaiViet(int id, string idUser);
    }

    public class DienDanBinhLuanRepository : RepositoryBase<DienDanBinhLuan>, IDienDanBinhLuanRepository
    {
        public DienDanBinhLuanRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public IEnumerable<DienDanBinhLuan> GetByBaiViet(int id, string idUser)
        {
            var query = DbContext.DienDanBinhLuans.Where(x => x.IdBaiViet == id && !x.Delete && x.Status)
                .IncludeOptimized(z => z.TaiKhoanTao)
                .IncludeOptimized(z => z.TapTinDinhKems)
                .IncludeOptimized(z => z.Likes.Where(a => a.IdUser == idUser));
            return query;
        }
    }
}
