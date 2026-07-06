using System.Collections.Generic;
using System.Linq;
using Common;
using Data.Infrastructure;
using Data.Models;
using Z.EntityFramework.Plus;

namespace Data.Repositories
{
    public interface IDocumentRepository : IRepository<PortalDocument>
    {
        PortalDocument GetById(int id);
        IEnumerable<PortalDocumentCommon> GetAllList(int? idCategory, int? idCoQuanBanHanh, int? idHieuLuc);
    }
    public class PortalDocumentRepository : RepositoryBase<PortalDocument>, IDocumentRepository
    {
        public PortalDocumentRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public PortalDocument GetById(int id)
        {
            var query = DbContext.PortalDocuments.Where(x => x.Id == id)
                .IncludeOptimized(z => z.DocumentCategory)
                .IncludeOptimized(z => z.CoQuanBanHanh)
                .IncludeOptimized(z => z.ThayTheVanban);
            return query.SingleOrDefault();
        }

        public IEnumerable<PortalDocumentCommon> GetAllList(int? idCategory, int? idCoQuanBanHanh, int? idHieuLuc)
        {
            var query = from post in DbContext.PortalDocuments
                        join u1 in DbContext.Users on post.CreatedBy.ToLower() equals u1.Id.ToLower() into ps1
                        from p1 in ps1.DefaultIfEmpty()
                        join u2 in DbContext.Users on post.PublicBy.ToLower() equals u2.Id.ToLower() into ps2
                        from p2 in ps2.DefaultIfEmpty()
                        join c in DbContext.PortalCoQuanBanHanhs on post.IdCoQuanBanHanh equals c.Id into pc
                        from p3 in pc.DefaultIfEmpty()
                        join d in DbContext.PortalDocumentCategories on post.IdCategory equals d.Id into pd
                        from p4 in pd.DefaultIfEmpty()
                        where (idCategory == null || post.IdCategory == idCategory) && (idCoQuanBanHanh == null || post.IdCoQuanBanHanh == idCoQuanBanHanh) && (idHieuLuc == null || post.TinhTrang == idHieuLuc)
                        select new PortalDocumentCommon
                        {
                            Id = post.Id,
                            IdCategory = post.IdCategory,
                            IdCoQuanBanHanh = post.IdCoQuanBanHanh,
                            IdThayTheVanBan = post.IdThayTheVanBan,
                            Name = post.Name,
                            TenLoaiVanBan = p4.Name,
                            TenCoQuan = p3.TenCoQuan,
                            Code = post.Code,
                            DateIssued = post.DateIssued,
                            Signer = post.Signer,
                            AgencyIssued = post.AgencyIssued,
                            EffectiveDate = post.EffectiveDate,
                            PublicDate = post.PublicDate,
                            PublicBy = post.PublicBy,
                            Alias = post.Alias,
                            FilePath = post.FilePath,
                            Description = post.Description,
                            Content = post.Content,
                            Source = post.Source,
                            TinhTrang = post.TinhTrang,
                            ToChucCaNhan = post.ToChucCaNhan,
                            CreatedBy = post.CreatedBy,
                            CreatedDate = post.CreatedDate,
                            NguoiTao = p1.UserName,
                            NguoiDuyet = p2.UserName,
                            Status = post.Status
                        }
                         ;
            return query;
        }
    }
}
