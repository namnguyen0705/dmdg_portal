using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DXHopDongXayDungTapTinRepository : IRepository<Portal_DXHopDongXayDungTapTins>
    {

    }

    public class Portal_DXHopDongXayDungTapTinRepository : RepositoryBase<Portal_DXHopDongXayDungTapTins>, IPortal_DXHopDongXayDungTapTinRepository
    {
        public Portal_DXHopDongXayDungTapTinRepository(IDbFactory dbFactory) : base(dbFactory)
        {
            
        }
    }
}
