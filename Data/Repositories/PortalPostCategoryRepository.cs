using System.Collections.Generic;
using System.Linq;
using Data.Infrastructure;
using Data.Models;
using Z.EntityFramework.Plus;

namespace Data.Repositories
{
    public interface IPostCategoryRepository : IRepository<PortalPostCategory>
    {
        IEnumerable<PortalPostCategory> GetHome();
    }

    public class PortalPostCategoryRepository : RepositoryBase<PortalPostCategory>, IPostCategoryRepository
    {
        public PortalPostCategoryRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public IEnumerable<PortalPostCategory> GetHome()
        {
            var query = DbContext.PortalPostCategories.Where(x => x.Status && x.HomeFlag == true)
                .IncludeOptimized(z => z.Posts.Where(a => a.Status && !a.Delete && a.Status == true && a.HomeFlag == true).OrderByDescending(c=>c.Id).Take(4));
            return query.OrderBy(x=>x.DisplayOrder);
        }
    }
}
