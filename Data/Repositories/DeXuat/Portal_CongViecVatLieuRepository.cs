using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_CongViecVatLieuRepository : IRepository<Portal_CongViecVatLieu>
    {

    }
    public class Portal_CongViecVatLieuRepository:RepositoryBase<Portal_CongViecVatLieu>, IPortal_CongViecVatLieuRepository
    {
        public Portal_CongViecVatLieuRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
