using Data.Infrastructure;
using Data.Models;
using Common;
using System.Collections.Generic;
using System.Linq;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DXDonGiaRepository : IRepository<Portal_DXDonGia>
    {
        List<Portal_DXDonGiaCommon> GetListPagging();
    }

    public class Portal_DXDonGiaRepository : RepositoryBase<Portal_DXDonGia>, IPortal_DXDonGiaRepository
    {
        public Portal_DXDonGiaRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }

        public List<Portal_DXDonGiaCommon> GetListPagging()
        {
            var query = (from f in DbContext.Portal_DXDonGias
                         join p in DbContext.Users on f.CreatedBy equals p.Id into pf
                         join p in DbContext.Users on f.ThamKhaoBy equals p.Id into pt
                         join tr in DbContext.Portal_DanhMucTrangThaiDinhMuc on f.IdTrangThai equals tr.Id
                         from p in pf.DefaultIfEmpty()
                         select new Portal_DXDonGiaCommon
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
                             ListFile = (from t in DbContext.Portal_DXDonGiaTapTins
                                         where t.IDDonGia == f.Id
                                         select new Portal_DXDonGiaTapTinCommon
                                         {
                                             Id = t.Id,
                                             IDDonGia = t.IDDonGia,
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
