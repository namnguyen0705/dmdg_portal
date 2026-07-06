using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Infrastructure;
using Data.Models;
using Z.EntityFramework.Plus;

namespace Data.Repositories
{
    public interface ICommentRepository : IRepository<PortalComment>
    {
        IEnumerable<PortalComment> GetFilter();
    }
    public class PortalCommentRepository : RepositoryBase<PortalComment>, ICommentRepository
    {
        public PortalCommentRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public IEnumerable<PortalComment> GetFilter()
        {
            var query = DbContext.PortalComments.Where(x => !x.Delete)
                .IncludeOptimized(z => z.Post);
            return query;
        }
    }
}
