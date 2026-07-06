using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface ILibraryDetailRepository : IRepository<PortalLibraryDetail>
    {
    }

    public class LibraryDetailRepository : RepositoryBase<PortalLibraryDetail>, ILibraryDetailRepository
    {
        public LibraryDetailRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
