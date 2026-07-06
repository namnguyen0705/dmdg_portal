using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DXDinhMucTapTinRepository : IRepository<Portal_DXDinhMucTapTins>
    {

    }

    public class Portal_DXDinhMucTapTinRepository : RepositoryBase<Portal_DXDinhMucTapTins>, IPortal_DXDinhMucTapTinRepository
    {
        public Portal_DXDinhMucTapTinRepository(IDbFactory dbFactory) : base(dbFactory)
        {
            
        }
    }
}
