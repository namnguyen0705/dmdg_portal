using System.Linq;
using Data.Infrastructure;
using Data.Models;
using Z.EntityFramework.Plus;

namespace Data.Repositories
{
    public interface ILibraryRepository : IRepository<PortalLibrary>
    {
        PortalLibrary GetById(int id);
    }

    public class LibraryRepository : RepositoryBase<PortalLibrary>, ILibraryRepository
    {
        public LibraryRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public PortalLibrary GetById(int id)
        {
            var query = DbContext.PortalLibraries.Where(x => x.Id == id)
                .IncludeOptimized(z => z.PortalLibraryDetails);
            return query.SingleOrDefault();
        }
    }
}
