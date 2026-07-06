using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IAppUserRepository : IRepository<AppUser>
    {
        IEnumerable<AppRole> GetRoles(string id);
        bool CheckUserBySoCMT(string cmt);
    }

    public class AppUserRepository : RepositoryBase<AppUser>, IAppUserRepository
    {
        public AppUserRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public IEnumerable<AppRole> GetRoles(string id)
        {
            var query = (from ur in DbContext.UserRoles
                         join r in DbContext.AppRoles on ur.RoleId equals r.Id
                         where ur.UserId == id
                         select r);
            return query;
        }
        public bool CheckUserBySoCMT(string cmt)
        {
            var query = (from u in DbContext.Users
                         where u.SoChungMinhThu == cmt
                         select u).ToList();
            return query.Count() > 0 ? true:false;
        }
    }
}
