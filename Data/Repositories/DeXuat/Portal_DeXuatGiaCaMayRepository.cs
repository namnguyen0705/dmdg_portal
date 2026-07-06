using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DeXuatGiaCaMayRepository : IRepository<Portal_DeXuatCaMayVaTBTC>
    {

    }
    public class Portal_DeXuatGiaCaMayRepository:RepositoryBase<Portal_DeXuatCaMayVaTBTC>, IPortal_DeXuatGiaCaMayRepository
    {
        public Portal_DeXuatGiaCaMayRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
