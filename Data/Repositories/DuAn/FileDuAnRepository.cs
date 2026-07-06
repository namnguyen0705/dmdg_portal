using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IFileDuAnRepository : IRepository<FileDuAn>
    {
    }

    public class FileDuAnRepository : RepositoryBase<FileDuAn>, IFileDuAnRepository
    {
        public FileDuAnRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
