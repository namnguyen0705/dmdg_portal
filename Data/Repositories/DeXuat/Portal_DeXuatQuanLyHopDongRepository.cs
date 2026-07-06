using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DeXuatQuanLyHopDongRepository : IRepository<Portal_DeXuatQuanLyHopDongXayDung>
    {

    }
    public class Portal_DeXuatQuanLyHopDongRepository:RepositoryBase<Portal_DeXuatQuanLyHopDongXayDung>, IPortal_DeXuatQuanLyHopDongRepository
    {
        public Portal_DeXuatQuanLyHopDongRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
