using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DXSuatVonDauTuTapTinRepository : IRepository<Portal_DXSuatVonDauTuTapTins>
    {

    }

    public class Portal_DXSuatVonDauTuTapTinRepository : RepositoryBase<Portal_DXSuatVonDauTuTapTins>, IPortal_DXSuatVonDauTuTapTinRepository
    {
        public Portal_DXSuatVonDauTuTapTinRepository(IDbFactory dbFactory) : base(dbFactory)
        {
            
        }
    }
}
