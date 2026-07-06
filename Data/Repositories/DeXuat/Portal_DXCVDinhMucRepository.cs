using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DXCVDinhMucRepository : IRepository<Portal_DXCVDinhMuc>
    {

    }

    public class Portal_DXCVDinhMucRepository : RepositoryBase<Portal_DXCVDinhMuc>, IPortal_DXCVDinhMucRepository
    {
        public Portal_DXCVDinhMucRepository(IDbFactory dbFactory) : base(dbFactory)
        {
            
        }
    }
}
