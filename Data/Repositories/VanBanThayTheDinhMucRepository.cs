using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface IVanBanThayTheDinhMucRepository : IRepository<VanBanThayTheDinhMucs>
    {

    }
    public class VanBanThayTheDinhMucRepository: RepositoryBase<VanBanThayTheDinhMucs>, IVanBanThayTheDinhMucRepository
    {
        public VanBanThayTheDinhMucRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
