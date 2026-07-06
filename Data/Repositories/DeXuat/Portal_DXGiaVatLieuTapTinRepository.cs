using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DXGiaVatLieuTapTinRepository : IRepository<Portal_DXGiaVatLieuTapTins>
    {

    }

    public class Portal_DXGiaVatLieuTapTinRepository : RepositoryBase<Portal_DXGiaVatLieuTapTins>, IPortal_DXGiaVatLieuTapTinRepository
    {
        public Portal_DXGiaVatLieuTapTinRepository(IDbFactory dbFactory) : base(dbFactory)
        {
            
        }
    }
}
