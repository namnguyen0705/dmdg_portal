using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DeXuatVatLieuRepository : IRepository<Portal_DeXuatGiaVatLieu>
    {

    }
    public class Portal_DeXuatVatLieuRepository:RepositoryBase<Portal_DeXuatGiaVatLieu>, IPortal_DeXuatVatLieuRepository
    {
        public Portal_DeXuatVatLieuRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
