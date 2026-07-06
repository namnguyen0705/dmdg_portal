using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DXCMDinhMucRepository : IRepository<Portal_DXCMDinhMuc>
    {

    }

    public class Portal_DXCMDinhMucRepository : RepositoryBase<Portal_DXCMDinhMuc>, IPortal_DXCMDinhMucRepository
    {
        public Portal_DXCMDinhMucRepository(IDbFactory dbFactory) : base(dbFactory)
        {
            
        }
    }
}
