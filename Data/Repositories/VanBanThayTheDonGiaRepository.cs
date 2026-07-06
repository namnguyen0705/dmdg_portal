using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface IVanBanThayTheDonGiaRepository : IRepository<VanBanThayTheDonGias> { }

    public class VanBanThayTheDonGiaRepository: RepositoryBase<VanBanThayTheDonGias>, IVanBanThayTheDonGiaRepository
    {
        public VanBanThayTheDonGiaRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
