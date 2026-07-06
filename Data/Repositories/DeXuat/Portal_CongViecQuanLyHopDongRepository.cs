using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_CongViecQuanLyHopDongRepository : IRepository<Portal_CongViecHopDongXayDung>
    {

    }
    public class Portal_CongViecQuanLyHopDongRepository:RepositoryBase<Portal_CongViecHopDongXayDung>, IPortal_CongViecQuanLyHopDongRepository
    {
        public Portal_CongViecQuanLyHopDongRepository(IDbFactory dbFactory):base(dbFactory)
        {

        }
    }
}
