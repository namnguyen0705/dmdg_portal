using Data.Infrastructure;
using Data.Models;
using Common;
using System.Collections.Generic;
using System.Linq;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DXHopDongXayDungRepository : IRepository<Portal_DXHopDongXayDung>
    {
        List<Portal_DXHopDongXayDungCommon> GetListPagging();
    }

    public class Portal_DXHopDongXayDungRepository : RepositoryBase<Portal_DXHopDongXayDung>, IPortal_DXHopDongXayDungRepository
    {
        public Portal_DXHopDongXayDungRepository(IDbFactory dbFactory) : base(dbFactory)
        {
            
        }

        public List<Portal_DXHopDongXayDungCommon> GetListPagging()
        {
            var query = (from f in DbContext.Portal_DXHopDongXayDungs
                         join p in DbContext.Users on f.CreatedBy equals p.Id into pf
                         join p in DbContext.Users on f.ThamKhaoBy equals p.Id into pt
                         join tr in DbContext.Portal_DanhMucTrangThaiDinhMuc on f.IdTrangThai equals tr.Id
                         from p in pf.DefaultIfEmpty()
                         select new Portal_DXHopDongXayDungCommon
                         {
                             Id = f.Id,
                             Ten = f.Ten,
                             SoBanHanh = f.SoBanHanh,
                             NgayBanHanh = f.NgayBanHanh,
                             HieuLuc = f.HieuLuc,
                             DuongDanFile = f.DuongDanFile,
                             DuongDanFileEx = f.DuongDanFileEx,
                             IdCoQuanBanHanh = f.IdCoQuanBanHanh,
                             TenCoQuanBanHanh = f.TenCoQuanBanHanh,
                             IdHieuLucDinhMuc = f.IdHieuLucDinhMuc,
                             IdTrangThai = f.IdTrangThai,
                             NguoiGui = p.UserName,
                             TenTrangThai = tr.TenTrangThai,
                             ListFile = (from t in DbContext.Portal_DXHopDongXayDungTapTins
                                         where t.IDHopDongXayDung == f.Id
                                         select new Portal_DXHopDongXayDungTapTinCommon
                                         {
                                             Id = t.Id,
                                             IDHopDongXayDung = t.IDHopDongXayDung,
                                             TapTin = t.TapTin,
                                             TenTapTin = t.TenTapTin,
                                             DungLuongTapTin = t.DungLuongTapTin
                                         }),
                             DaImportFile = f.DaImportFile,
                             ThamKhaoTen = pt.FirstOrDefault().UserName,
                             CreatedDate = f.CreatedDate,
                             ThamKhaoDate = f.ThamKhaoDate
                         });
            return query.ToList();
        }
    }
}
