using System.Collections.Generic;
using System.Linq;
using Data.Infrastructure;
using Data.Models;
using WebAPI.Models;
using Z.EntityFramework.Plus;

namespace Data.Repositories
{
    public interface IDuAnCongTrinhRepository : IRepository<DuAnCongTrinh>
    {
        List<DuAnCongTrinhPortal> GetDuAnCongTrinhPortal();
    }

    public class DuAnCongTrinhRepository : RepositoryBase<DuAnCongTrinh>, IDuAnCongTrinhRepository
    {
        public DuAnCongTrinhRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public List<DuAnCongTrinhPortal> GetDuAnCongTrinhPortal()
        {
            var query = (from d in DbContext.DuAnCongTrinhs
                         where d.Status
                         select new DuAnCongTrinhPortal
                         {
                             IdDuAn = d.IdDuAn,
                             TenDuAn = d.TenDuAn,
                             DiaDiem = d.DiaDiem,
                             ChuDauTu = d.ChuDauTu != null ? d.ChuDauTu : "",
                             TMDT = d.TMDT,
                             SuatDauTuGiaTri = d.SuatDauTuGiaTri,
                             SuatDauTuDonVi = d.SuatDauTuDonVi,
                             DuongDanFile = d.DuongDanFile,
                             TenCongTrinh = d.TenCongTrinh,
                             TapTin = DbContext.FileDuAns.Where(f => f.Id.ToString() == d.DuongDanFile).FirstOrDefault().DuongDanFile
                         });
            return query.ToList();
        }
    }
}