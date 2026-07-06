using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DXCMDonGiaRepository : IRepository<Portal_DXCMDonGia>
    {

    }

    public class Portal_DXCMDonGiaRepository : RepositoryBase<Portal_DXCMDonGia>, IPortal_DXCMDonGiaRepository
    {
        public Portal_DXCMDonGiaRepository(IDbFactory dbFactory) : base(dbFactory)
        {
            
        }
    }
}
