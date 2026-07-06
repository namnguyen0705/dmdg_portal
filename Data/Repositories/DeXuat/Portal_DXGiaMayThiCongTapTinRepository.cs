using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DXGiaMayThiCongTapTinRepository : IRepository<Portal_DXGiaMayThiCongTapTins>
    {

    }

    public class Portal_DXGiaMayThiCongTapTinRepository : RepositoryBase<Portal_DXGiaMayThiCongTapTins>, IPortal_DXGiaMayThiCongTapTinRepository
    {
        public Portal_DXGiaMayThiCongTapTinRepository(IDbFactory dbFactory) : base(dbFactory)
        {
            
        }
    }
}
