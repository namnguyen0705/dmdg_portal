using Data.Infrastructure;
using Data.Models.DienDan;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.DienDan
{
    public interface IDienDanTapTinDinhKemRepository : IRepository<DienDanTapTinDinhKem>
    {
    }

    public class DienDanTapTinDinhKemRepository : RepositoryBase<DienDanTapTinDinhKem>, IDienDanTapTinDinhKemRepository
    {
        public DienDanTapTinDinhKemRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
