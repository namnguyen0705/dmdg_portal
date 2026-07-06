using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IFileRepository : IRepository<PortalFile>
    {
    }

    public class PortalFileRepository : RepositoryBase<PortalFile>, IFileRepository
    {
        public PortalFileRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
