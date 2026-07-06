using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DeXuatChiSoGiaRepository:IRepository<Portal_DeXuatChiSoGia>
    {

    }
    public class Portal_DeXuatChiSoGiaRepository:RepositoryBase<Portal_DeXuatChiSoGia>, IPortal_DeXuatChiSoGiaRepository
    {
        public Portal_DeXuatChiSoGiaRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
