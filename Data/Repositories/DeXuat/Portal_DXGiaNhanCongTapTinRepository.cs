using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DXGiaNhanCongTapTinRepository : IRepository<Portal_DXGiaNhanCongTapTins>
    {

    }

    public class Portal_DXGiaNhanCongTapTinRepository : RepositoryBase<Portal_DXGiaNhanCongTapTins>, IPortal_DXGiaNhanCongTapTinRepository
    {
        public Portal_DXGiaNhanCongTapTinRepository(IDbFactory dbFactory) : base(dbFactory)
        {
            
        }
    }
}
