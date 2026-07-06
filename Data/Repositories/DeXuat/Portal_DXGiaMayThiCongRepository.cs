using Data.Infrastructure;
using Data.Models;
using Common;
using System.Collections.Generic;
using System.Linq;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DXGiaMayThiCongRepository : IRepository<Portal_DXGiaMayThiCong>
    {
        List<Portal_DXGiaVatLieuCommon> GetListPagging();
    }

    public class Portal_DXGiaMayThiCongRepository : RepositoryBase<Portal_DXGiaMayThiCong>, IPortal_DXGiaMayThiCongRepository
    {
        public Portal_DXGiaMayThiCongRepository(IDbFactory dbFactory) : base(dbFactory)
        {
            
        }

        public List<Portal_DXGiaVatLieuCommon> GetListPagging()
        {
            var query = (from f in DbContext.Portal_DXGiaMayThiCongs
                         join p in DbContext.Users on f.CreatedBy equals p.Id into pf
                         join p in DbContext.Users on f.ThamKhaoBy equals p.Id into pt
                         join tr in DbContext.Portal_DanhMucTrangThaiDinhMuc on f.IdTrangThai equals tr.Id
                         from p in pf.DefaultIfEmpty()
                         select new Portal_DXGiaVatLieuCommon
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
                             ListFile = (from t in DbContext.Portal_DXGiaMayThiCongTapTins
                                         where t.IDBangGia == f.Id
                                         select new Portal_DXGiaVatLieuTapTinCommon
                                         {
                                             Id = t.Id,
                                             IDBangGia = t.IDBangGia,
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
