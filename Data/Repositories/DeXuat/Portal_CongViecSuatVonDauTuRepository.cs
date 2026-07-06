using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_CongViecSuatVonDauTuRepository : IRepository<Portal_CongViecSuatVonDauTu>
    {

    }
    public class Portal_CongViecSuatVonDauTuRepository:RepositoryBase<Portal_CongViecSuatVonDauTu>, IPortal_CongViecSuatVonDauTuRepository
    {
        public Portal_CongViecSuatVonDauTuRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
