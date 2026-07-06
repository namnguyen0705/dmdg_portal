using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_CongViecChiSoGiaRepository : IRepository<Portal_CongViecChiSoGia>
    {

    }
    public class Portal_CongViecChiSoGiaRepository:RepositoryBase<Portal_CongViecChiSoGia>, IPortal_CongViecChiSoGiaRepository
    {
        public Portal_CongViecChiSoGiaRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
