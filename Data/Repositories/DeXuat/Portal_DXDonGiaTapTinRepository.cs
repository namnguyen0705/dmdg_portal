using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DXDonGiaTapTinRepository : IRepository<Portal_DXDonGiaTapTins>
    {

    }

    public class Portal_DXDonGiaTapTinRepository : RepositoryBase<Portal_DXDonGiaTapTins>, IPortal_DXDonGiaTapTinRepository
    {
        public Portal_DXDonGiaTapTinRepository(IDbFactory dbFactory) : base(dbFactory)
        {
            
        }
    }
}
