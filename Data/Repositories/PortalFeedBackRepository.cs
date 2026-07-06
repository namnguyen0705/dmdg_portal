using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IFeedbackRepository : IRepository<PortalFeedback>
    {
    }

    public class FeedbackRepository : RepositoryBase<PortalFeedback>, IFeedbackRepository
    {
        public FeedbackRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
