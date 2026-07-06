using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories.DeXuatDinhMuc
{
    public interface IPortal_FileDeXuatRepository : IRepository<Portal_FileDeXuat>
    {
    }

    public class Portal_FileDeXuatRepository : RepositoryBase<Portal_FileDeXuat>, IPortal_FileDeXuatRepository
    {
        public Portal_FileDeXuatRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
