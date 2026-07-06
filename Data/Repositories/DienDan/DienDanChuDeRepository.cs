using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Infrastructure;
using Data.Models.DienDan;

namespace Data.Repositories.DienDan
{
    public interface IDienDanChuDeRepository : IRepository<DienDanChuDe>
    {
    }

    public class DienDanChuDeRepository : RepositoryBase<DienDanChuDe>, IDienDanChuDeRepository
    {
        public DienDanChuDeRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
