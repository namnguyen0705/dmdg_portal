using Common;
using System.Collections.Generic;
using Data.Infrastructure;
using System.Linq;
using Data.Models;

namespace Data.Repositories
{
    public interface IAppRoleRepository : IRepository<AppRole>
    {
        IEnumerable<UserRole> GetAllUserAdmin();
        IEnumerable<UserRole> GetAllUserQuanTri();
    }

    public class AppRoleRepository : RepositoryBase<AppRole>, IAppRoleRepository
    {
        public AppRoleRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public IEnumerable<UserRole> GetAllUserAdmin()
        {
            var role = (from r in DbContext.AppRoles
                        join ur in DbContext.UserRoles on r.Id equals ur.RoleId
                        where r.Name == "Admin"
                        select new UserRole
                        {
                            RoleId = ur.RoleId,
                            UserId = ur.UserId,
                            RoleName = r.Description
                        });
            return role;
        }

        public IEnumerable<UserRole> GetAllUserQuanTri()
        {
            var role = (from r in DbContext.AppRoles
                        join ur in DbContext.UserRoles on r.Id equals ur.RoleId
                        join u in DbContext.Users on ur.UserId equals u.Id
                        where r.Name == "Admin" || r.Name == "QUANTRI" || r.Name == "BIENTAP"
                        select new UserRole
                        {
                            RoleId = ur.RoleId,
                            UserId = ur.UserId,
                            RoleName = r.Description,
                            FullName = u.FullName
                        });
            return role;
        }
    }
}
