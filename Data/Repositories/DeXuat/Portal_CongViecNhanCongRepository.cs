using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_CongViecNhanCongRepository:IRepository<Portal_CongViecNhanCong> { }
    class Portal_CongViecNhanCongRepository:RepositoryBase<Portal_CongViecNhanCong>, IPortal_CongViecNhanCongRepository
    {
        public Portal_CongViecNhanCongRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
