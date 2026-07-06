using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common;
using Data.Abstract;
using Data.Enum;
using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories.DeXuatDinhMuc
{
    public interface IPortal_DinhMucRepository : IRepository<Portal_DinhMuc>
    {
        Type GetTypeDinhMuc(int idLoai);
        List<Portal_DinhMucCommon> GetDinhMuc();
    }

    public class Portal_DinhMucRepository : RepositoryBase<Portal_DinhMuc>, IPortal_DinhMucRepository
    {
        public Portal_DinhMucRepository(IDbFactory dbFactory) : base(dbFactory)
        {
            
        }

        public List<Portal_DinhMucCommon> GetDinhMuc()
        {
            var query = (from d in DbContext.Portal_DinhMuc
                         join dm in DbContext.Portal_DanhMucTrangThaiDinhMuc on d.IdTrangThaiDinhMuc equals dm.Id 
                         join u in DbContext.Users on d.CreatedBy equals u.Id
                         select new Portal_DinhMucCommon
                         {
                             Id = d.Id,
                            TenDinhMuc = d.TenDinhMuc,
                            SoBanHanh = d.SoBanHanh,
                            NgayBanHanh = d.NgayBanHanh,
                            HieuLuc = d.HieuLuc,
                            DuongDanFile = d.DuongDanFile,
                            DuongDanFileEx = d.DuongDanFileEx,
                            IdCoQuanBanHanh = d.IdCoQuanBanHanh,
                            TenCoQuanBanHanh = d.TenCoQuanBanHanh,
                            IdHieuLucDinhMuc = d.IdHieuLucDinhMuc,
                            IdTrangThaiDinhMuc = d.IdTrangThaiDinhMuc,
                            IdLoaiDinhMuc = d.IdLoaiDinhMuc,
                            DaImportFile = d.DaImportFile,
                            NguoiGui = u.UserName,
                            TenTrangThai = dm.TenTrangThai
                         });
            return query.ToList();
        }

        public Type GetTypeDinhMuc(int idLoai)
        {
            Type result;
            switch (idLoai)
            {
                case (int)EDeXuatDinhMuc.DinhMucVatLieu:
                    result = typeof(Portal_CongViecDinhMucVatLieu);
                    break;
                case (int)EDeXuatDinhMuc.DinhMucNhanCong:
                    result = typeof(Portal_CongViecDinhMuc_NSLD);
                    break;
                case (int)EDeXuatDinhMuc.DinhMucMayThiCong:
                    result = typeof(Portal_CongViecDinhMuc_NSMVaTBTC);
                    break;
                case (int)EDeXuatDinhMuc.DinhMucDuToan:
                    result = typeof(Portal_CongViecDinhMuc_DuToanXayDung);
                    break;
                case (int)EDeXuatDinhMuc.DinhMucChiPhiQuanLy:
                    result = typeof(Portal_CongViecDinhMuc_ChiPhiTKXD);
                    break;
                default:
                    result = typeof(Portal_CongViecDinhMuc_ChiPhiGianTiep);
                    break;
            }
            return result;
        }
    }
}
