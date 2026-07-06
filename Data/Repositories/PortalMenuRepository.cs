using System.Collections.Generic;
using System.Linq;
using Data.Infrastructure;
using Data.Models;
using Z.EntityFramework.Plus;

namespace Data.Repositories
{
    public interface IMenuRepository : IRepository<PortalMenu>
    {
        IEnumerable<PortalMenu> GetMenuTraCuuByUrl(string url, bool isMenuTraCuu);
        IEnumerable<PortalMenu> GetMenuTrangChuUrl();
        IEnumerable<PortalMenu> GetMenuMobile();
        IEnumerable<PortalMenu> GetAllChild();
    }

    public class PortalMenuRepository : RepositoryBase<PortalMenu>, IMenuRepository
    {
        public PortalMenuRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public IEnumerable<PortalMenu> GetMenuTraCuuByUrl(string url, bool isMenuTraCuu)
        {
            var query = DbContext.PortalMenus.Where(x => (isMenuTraCuu == false || x.Parent.IsMenuTraCuu == isMenuTraCuu) && x.Parent.Status && x.Status && x.Parent.Url == url)
                .IncludeOptimized(z => z.Childrens.OrderBy(y => y.DisplayOrder))
                .IncludeOptimized(z => z.Childrens.OrderBy(y => y.DisplayOrder))
                .IncludeOptimized(z => z.Childrens.OrderBy(y => y.DisplayOrder).Select(a => a.Childrens.Where(b => b.Status).OrderBy(y => y.DisplayOrder))).ToList();
            return query;
        }

        public IEnumerable<PortalMenu> GetMenuTrangChuUrl()
        {
            var query = DbContext.PortalMenus.Where(x => x.IsMenuChinh && x.ParentId == null && x.Status)
                .IncludeOptimized(z => z.Childrens.Where(a => a.IsMenuTraCuu == false && a.Status).OrderBy(a=>a.DisplayOrder)).OrderBy(y=>y.DisplayOrder);
            return query;
        }

        public IEnumerable<PortalMenu> GetMenuMobile()
        {
            var query = DbContext.PortalMenus.Where(x => x.ParentId == null && x.Status)
                .IncludeOptimized(z => z.Childrens.OrderBy(y => y.DisplayOrder).Select(a => a.Childrens.Where(b => b.Status).OrderBy(y => y.DisplayOrder))).ToList();
            return query;
        }

        public IEnumerable<PortalMenu> GetAllChild()
        {
            var query = DbContext.PortalMenus.Where(x => x.Status)
                .IncludeOptimized(z => z.Childrens);
            return query;
        }
    }
}
