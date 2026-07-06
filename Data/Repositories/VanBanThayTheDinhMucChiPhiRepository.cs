using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface IVanBanThayTheDinhMucChiPhiRepository: IRepository<VanBanThayTheDinhMucChiPhis>
    {

    }
    public class VanBanThayTheDinhMucChiPhiRepository: RepositoryBase<VanBanThayTheDinhMucChiPhis>, IVanBanThayTheDinhMucChiPhiRepository
    {
        public VanBanThayTheDinhMucChiPhiRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
