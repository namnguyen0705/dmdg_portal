using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common;
using Data.Infrastructure;
using Data.Models.DienDan;
using Z.EntityFramework.Plus;

namespace Data.Repositories.DienDan
{
    public interface IDienDanBaiVietRepository : IRepository<DienDanBaiViet>
    {
        IEnumerable<DienDanBaiViet> GetAllByChuDe(int id, bool ghim);
        DienDanBaiViet GetById(int id,string idUser);
    }

    public class DienDanBaiVietRepository : RepositoryBase<DienDanBaiViet>, IDienDanBaiVietRepository
    {
        public DienDanBaiVietRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public IEnumerable<DienDanBaiViet> GetAllByChuDe(int id, bool ghim)
        {
            var query = DbContext.DienDanBaiViets.Where(x => x.Status && !x.Delete && x.Ghim == ghim && x.PheDuyet == 2 && x.IdChuDe == id)
                .IncludeOptimized(z => z.TaiKhoanTao)
                .IncludeOptimized(z => z.BinhLuans.OrderByDescending(a => a.UpdatedDate).FirstOrDefault())
                .IncludeOptimized(z => z.BinhLuans.OrderByDescending(a => a.UpdatedDate).FirstOrDefault().TaiKhoanTao);
            return query;
        }

        public DienDanBaiViet GetById(int id, string idUser)
        {
            var query = DbContext.DienDanBaiViets.Where(x => x.Id == id && !x.Delete && x.Status)
                .IncludeOptimized(z => z.TaiKhoanTao)
                .IncludeOptimized(z => z.TapTinDinhKems)
                .IncludeOptimized(z => z.Likes.Where(a => a.IdUser == idUser));
            return query.SingleOrDefault();
        }

        public List<ListDienDanBaiViet> GetListAdmin(int id, string idUser)
        {
            var query = from b in DbContext.DienDanBaiViets.Where(x => !x.Delete)
                        join u in DbContext.Users on b.IdTaiKhoanTao equals u.Id
                        select new ListDienDanBaiViet
                        {
                            Id = b.Id,
                            IdChuDe = b.IdChuDe,
                            Ten = b.Ten,
                            Alias = b.Alias,
                            MoTa = b.MoTa,
                            NoiDung = b.NoiDung,
                            View = b.View,
                            SoBinhLuan = b.SoBinhLuan,
                            TenTaiKhoanTao = b.TenTaiKhoanTao,
                            IdTaiKhoanTao = b.IdTaiKhoanTao,
                            SoLike = b.SoLike,
                            Ghim = b.Ghim,
                            FlagHome = b.FlagHome
                        };
            return query.ToList();
        }
    }
}
