using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface ISlideRepository : IRepository<PortalSlide>
    {
    }

    public class PortalSlideRepository : RepositoryBase<PortalSlide>, ISlideRepository
    {
        public PortalSlideRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
