using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DeXuatDonGiaRepository : IRepository<Portal_DeXuatDonGia>
    {
    }
    public class Portal_DeXuatDonGiaRepository:RepositoryBase<Portal_DeXuatDonGia>, IPortal_DeXuatDonGiaRepository
    {
        public Portal_DeXuatDonGiaRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
