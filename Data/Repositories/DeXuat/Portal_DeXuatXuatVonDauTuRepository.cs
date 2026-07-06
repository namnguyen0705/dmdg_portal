using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.DeXuat
{
    public interface IPortal_DeXuatXuatVonDauTuRepository : IRepository<Portal_DeXuatSuatVonDauTu>
    {

    }

    public class Portal_DeXuatXuatVonDauTuRepository:RepositoryBase<Portal_DeXuatSuatVonDauTu>, IPortal_DeXuatXuatVonDauTuRepository
    {
        public Portal_DeXuatXuatVonDauTuRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
