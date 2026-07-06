using System.Collections.Generic;
using System.Linq;
using Data.Infrastructure;
using Data.Models;
using Z.EntityFramework.Plus;

namespace Data.Repositories
{
    public interface IFunctionRepository : IRepository<Function>
    {
        List<Function> GetListFunctionWithPermission(string userId);
        IEnumerable<Function> GetListFunctionAndPermission(string idRole, string userId);
    }

    public class FunctionRepository : RepositoryBase<Function>, IFunctionRepository
    {
        public FunctionRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        /// <summary>
        /// Get list permission follow by permission
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public List<Function> GetListFunctionWithPermission(string userId)
        {
            var query = (from f in DbContext.Functions
                         join p in DbContext.Permissions on f.IdFunction equals p.FunctionId
                         join r in DbContext.AppRoles on p.RoleId equals r.Id
                         join ur in DbContext.UserRoles on r.Id equals ur.RoleId
                         join u in DbContext.Users on ur.UserId equals u.Id
                         where u.Id == userId && p.CanRead == true && f.Menu == true
                         select f);
            var parentIds = query.Select(x => x.ParentId).Distinct().ToList();
            var reQuery = query.Union(DbContext.Functions.Where(f => parentIds.Contains(f.IdFunction))).ToList();

            return reQuery;
        }
        public IEnumerable<Function> GetListFunctionAndPermission(string idRole, string userId)
        {
            if (!string.IsNullOrEmpty(userId))
            {
                var queryUser = from f in DbContext.Functions
                    join p in DbContext.Permissions on f.IdFunction equals p.FunctionId
                    join r in DbContext.AppRoles on p.RoleId equals r.Id
                    join ur in DbContext.UserRoles on r.Id equals ur.RoleId
                    join u in DbContext.Users on ur.UserId equals u.Id
                    where u.Id == userId && p.CanRead && f.Menu == true 
                                select f;
                var query1 = from f in DbContext.Functions.IncludeFilter(a =>
                        a.Permissions.FirstOrDefault(x => x.RoleId == idRole))
                    join u in queryUser on f.IdFunction equals u.IdFunction
                    select f;
                return query1.Distinct();

            }
            var query = from f in DbContext.Functions.IncludeFilter(a => a.Permissions.FirstOrDefault(x => x.RoleId == idRole))
                select f;
            return query;
        }
    }
}