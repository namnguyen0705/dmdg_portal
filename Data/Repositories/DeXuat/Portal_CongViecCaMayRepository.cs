using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_CongViecCaMayRepository : IRepository<Portal_CongViecGiaCaMayVaTBTC>
    {

    }
    public class Portal_CongViecCaMayRepository:RepositoryBase<Portal_CongViecGiaCaMayVaTBTC>, IPortal_CongViecCaMayRepository
    {
        public Portal_CongViecCaMayRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
