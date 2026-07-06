using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IHuongDanRepository : IRepository<PortalHuongDan>
    {
    }

    public class HuongDanRepository : RepositoryBase<PortalHuongDan>, IHuongDanRepository
    {
        public HuongDanRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
