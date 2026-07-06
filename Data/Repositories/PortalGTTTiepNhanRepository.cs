using Common;
using Data.Infrastructure;
using Data.Models;
using System.Collections.Generic;
using System.Linq;

namespace Data.Repositories
{
    public interface IGTTTiepNhanRepository : IRepository<PortalGTTTiepNhan>
    {
        List<GTTTiepNhanViewCommon> GetListView();
    }

    public class PortalGTTTiepNhanRepository : RepositoryBase<PortalGTTTiepNhan>, IGTTTiepNhanRepository
    {
        public PortalGTTTiepNhanRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }


        public List<GTTTiepNhanViewCommon> GetListView()
        {
            var query = (from f in DbContext.PortalGTTTiepNhans
                         join p in DbContext.Users on f.ToChucBaoGia equals p.Id into pf
                         from p in pf.DefaultIfEmpty()
                         join u1 in DbContext.Users on f.CreatedBy equals u1.Id into uf1
                         from u1 in uf1.DefaultIfEmpty()
                         join u2 in DbContext.Users on f.UpdatedBy equals u2.Id into uf2
                         from u2 in uf2.DefaultIfEmpty()
                         select new GTTTiepNhanViewCommon
                         {
                             Id = f.Id,
                             Name = f.Name,
                             ThoiDiemBaoGia = f.ThoiDiemBaoGia,
                             ThoiHanBaoGia = f.ThoiHanBaoGia,
                             TrangThai = f.TrangThai,
                             FilePath = f.FilePath,
                             FullName = p.FullName,
                             NguoiDaiDien = p.NguoiDaiDien,
                             PhoneNumber = p.PhoneNumber,
                             Email = p.Email,
                             Content = f.Content,
                             DiaDiemBaoGia = f.DiaDiemBaoGia,
                             Avatar = p.Avatar,
                             ToChucBaoGia = f.ToChucBaoGia,
                             AvatarDonVi = f.Avatar,
                             CreatedBy = f.CreatedBy,
                             CreatedDate = f.CreatedDate,
                             UpdatedBy = f.UpdatedBy,
                             UpdatedDate = f.UpdatedDate,
                             NguoiGui = u1.FullName,
                             NguoiDuyet = u2.FullName
                         });
            return query.ToList();
        }
    }
}
