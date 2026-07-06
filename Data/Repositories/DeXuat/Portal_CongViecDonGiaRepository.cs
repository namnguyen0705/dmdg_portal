using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_CongViecDonGiaRepository : IRepository<Portal_CongViecDonGia>
    {
    }
    public class Portal_CongViecDonGiaRepository : RepositoryBase<Portal_CongViecDonGia>, IPortal_CongViecDonGiaRepository
    {
        public Portal_CongViecDonGiaRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
