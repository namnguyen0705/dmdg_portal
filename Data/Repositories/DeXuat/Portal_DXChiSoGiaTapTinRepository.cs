using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DXChiSoGiaTapTinRepository : IRepository<Portal_DXChiSoGiaTapTins>
    {

    }

    public class Portal_DXChiSoGiaTapTinRepository : RepositoryBase<Portal_DXChiSoGiaTapTins>, IPortal_DXChiSoGiaTapTinRepository
    {
        public Portal_DXChiSoGiaTapTinRepository(IDbFactory dbFactory) : base(dbFactory)
        {
            
        }
    }
}
