using Data.Infrastructure;
using Data.Models;
using System.Collections.Generic;
using System.Linq;
using WebAPI.Models;

namespace Data.Repositories
{
    public interface IPostRepository : IRepository<PortalPost>
    {
        IEnumerable<PortalPost> GetAllByTag(string tag, int pageIndex, int pageSize, out int totalRow);
        IEnumerable<PortalPostCommon> GetAllList();
    }

    public class PortalPostRepository : RepositoryBase<PortalPost>, IPostRepository
    {
        public PortalPostRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public IEnumerable<PortalPost> GetAllByTag(string tag, int pageIndex, int pageSize, out int totalRow)
        {
            var query = from post in DbContext.PortalPosts
                        join postTag in DbContext.PortalPostTags on post.Id equals postTag.PostId
                where postTag.TagId == tag && post.Status
                orderby post.CreatedDate descending
                select post;

            totalRow = query.Count();

            query = query.Skip((pageIndex - 1) * pageSize).Take(pageSize);

            return query;
        }

        public IEnumerable<PortalPostCommon> GetAllList()
        {
            var query = from post in DbContext.PortalPosts
                        join u1 in DbContext.Users on post.CreatedBy.ToLower() equals u1.Id.ToLower() into ps1
                        from p1 in ps1.DefaultIfEmpty()
                        join u2 in DbContext.Users on post.PublicBy.ToLower() equals u2.Id.ToLower() into ps2
                        from p2 in ps2.DefaultIfEmpty()
                        select new PortalPostCommon {
                         Id = post.Id,
                        Name = post.Name,
                        Alias = post.Alias,
                        CategoryId = post.CategoryId,
                        Image = post.Image,
                        Description = post.Description,
                        Content = post.Content,
                        HomeFlag = post.HomeFlag,
                        HotFlag = post.HotFlag,
                        ViewCount = post.ViewCount,
                        MetaKeyword = post.MetaKeyword,
                        CreatedBy = post.CreatedBy,
                        CreatedDate = post.CreatedDate,
                        MetaDescription = post.MetaDescription,
                        Tags = post.Tags,
                        Status = post.Status,
                        HienThi = post.HienThi,
                        PublicBy = post.PublicBy,
                        PublicDate = post.PublicDate,
                        NguoiTao = p1.UserName,
                        NguoiDuyet = p2.UserName
                        };
            return query;
        }
    }
}
