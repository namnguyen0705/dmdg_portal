using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DeXuatGiaNhanCongRepository : IRepository<Portal_DeXuatGIaNhanCong>
    {

    }
    public class Portal_DeXuatGiaNhanCongRepository:RepositoryBase<Portal_DeXuatGIaNhanCong>, IPortal_DeXuatGiaNhanCongRepository
    {
        public Portal_DeXuatGiaNhanCongRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
