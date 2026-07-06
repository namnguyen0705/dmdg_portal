using Common;
using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Data.Repositories
{
    public interface IGTTRepository : IRepository<PortalGTT>
    {
        List<GTTViewCommon> GetListView();
        List<GTTPortalCommon> GetListForPortal();
        List<GTTDetailCommon> GetRelatedPosts(int id);
        GTTDetailCommon GetByID(int id);
    }

    public class PortalGTTRepository : RepositoryBase<PortalGTT>, IGTTRepository
    {
        public PortalGTTRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public List<GTTViewCommon> GetListView()
        {
            var query = (from f in DbContext.PortalGTTs
                         join p in DbContext.Users on f.ToChucBaoGia equals p.Id into pf
                         from p in pf.DefaultIfEmpty()
                         join u1 in DbContext.Users on f.CreatedBy equals u1.Id into uf1
                         from u1 in uf1.DefaultIfEmpty()
                         where f.Delete == false
                         orderby f.Order
                         select new GTTViewCommon
                         {
                             Id = f.Id,
                             Name = f.Name,
                             ThoiDiemBaoGia = f.ThoiDiemBaoGia,
                             ThoiHanBaoGia = f.ThoiHanBaoGia,
                             Status = f.Status,
                             FilePath = f.FilePath,
                             FullName = p.FullName,
                             NguoiDaiDien = p.NguoiDaiDien,
                             PhoneNumber = p.PhoneNumber,
                             Email = p.Email,
                             Content = f.Content,
                             Order = f.Order,
                             IdCoQuanBanHanh = f.IdCoQuanBanHanh,
                             Description = f.Description,
                             PortalGTTNhoms = f.PortalGTTNhoms.Select(x => new PortalGTTNhomViewCommon
                             {
                                 Id = x.Id,
                                 IDGTT = x.IDGTT,
                                 IDGTTTiepNhan = x.IDGTTTiepNhan,
                                 CategoryId = x.CategoryId
                             }),
                             AvatarDonVi = f.AvatarDonVi,
                             TenDonViBaoGia = f.DonViBaoGia,
                             CreatedBy = f.CreatedBy,
                             CreatedDate = f.CreatedDate,
                             NguoiGui = u1.FullName
                         });
            return query.ToList();
        }
        public List<GTTDetailCommon> GetRelatedPosts(int id)
        {
            var query = (from f in DbContext.PortalGTTs
                         join p in DbContext.Users on f.ToChucBaoGia equals p.Id into pf
                         from p in pf.DefaultIfEmpty()
                         where f.Delete == false && f.Status == true && f.Id != id 
                         orderby f.Order
                         select new GTTDetailCommon
                         {
                             Id = f.Id,
                             Name = f.Name,
                             Alias = f.Alias,
                             ThoiDiemBaoGia = f.ThoiDiemBaoGia,
                             ThoiHanBaoGia = f.ThoiHanBaoGia,
                             Status = f.Status,
                             FilePath = f.FilePath,
                             FullName = p.FullName,
                             NguoiDaiDien = p.NguoiDaiDien,
                             PhoneNumber = p.PhoneNumber,
                             Email = p.Email,
                             CreatedDate = f.CreatedDate,
                             NgayBanHanh = f.NgayBanHanh,
                             Content = f.Content,
                             Order = f.Order,
                             IdCoQuanBanHanh = f.IdCoQuanBanHanh,
                             Description = f.Description,
                             PortalGTTNhoms = f.PortalGTTNhoms.Select(x => new PortalGTTNhomViewCommon
                             {
                                 Id = x.Id,
                                 IDGTT = x.IDGTT,
                                 IDGTTTiepNhan = x.IDGTTTiepNhan,
                                 CategoryId = x.CategoryId
                             })
                         }).Take(10);
            return query.ToList();
        }
        public GTTDetailCommon GetByID(int id)
        {
            var query = (from f in DbContext.PortalGTTs
                         join p in DbContext.Users on f.ToChucBaoGia equals p.Id into pf 
                         from p in pf.DefaultIfEmpty()
                         where f.Id == id && f.Delete == false 
                         select new GTTDetailCommon
                         {
                             Id = f.Id,
                             Name = f.Name,
                             ThoiDiemBaoGia = f.ThoiDiemBaoGia,
                             ThoiHanBaoGia = f.ThoiHanBaoGia,
                             Status = f.Status,
                             FilePath = f.FilePath,
                             FullName = p.FullName,
                             NguoiDaiDien = p.NguoiDaiDien,
                             PhoneNumber = p.PhoneNumber,
                             Email = p.Email,
                             Content = f.Content,
                             Order = f.Order,
                             IdCoQuanBanHanh = f.IdCoQuanBanHanh,
                             Description = f.Description,
                             ViewCount = f.ViewCount,
                             TenDonViBaoGia = f.DonViBaoGia,
                             DonViBaoGia = f.DonViBaoGia,
                             PortalGTTNhoms = f.PortalGTTNhoms.Select(x => new PortalGTTNhomViewCommon
                             {
                                 Id = x.Id,
                                 IDGTT = x.IDGTT,
                                 IDGTTTiepNhan = x.IDGTTTiepNhan,
                                 CategoryId = x.CategoryId
                             }),
                             AvatarDonVi = f.AvatarDonVi
                         });
            return query.FirstOrDefault();
        }

        public List<GTTPortalCommon> GetListForPortal()
        {
            var query = (from f in DbContext.PortalGTTs
                         join p in DbContext.Users on f.ToChucBaoGia equals p.Id into pf
                         from p in pf.DefaultIfEmpty()
                         where f.Status == true && f.Delete == false
                         orderby f.Order 
                         select new GTTPortalCommon
                         {
                             Id = f.Id,
                             Alias = f.Alias,
                             Name = f.Name,
                             Order = f.Order,
                             FilePath = f.FilePath,
                             Image = f.Image,
                             Description = f.Description,
                             Content = f.Content,
                             SoHieu = f.SoHieu,
                             ThoiDiemBaoGia = f.ThoiDiemBaoGia,
                             ThoiHanBaoGia = f.ThoiHanBaoGia,
                             IdCoQuanBanHanh = f.IdCoQuanBanHanh,
                             FullName = p.FullName,
                             NguoiDaiDien = p.NguoiDaiDien,
                             PhoneNumber = p.PhoneNumber,
                             Email = p.Email,
                             Avatar = f.AvatarDonVi,
                             PortalGTTNhoms = f.PortalGTTNhoms.Where(x => x.CategoryId != null).Select(x => (int)x.CategoryId).ToList()
                         });
            return query.ToList();
        }
    }
}
