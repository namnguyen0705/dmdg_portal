using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface ILinhVucHoatDongRepository : IRepository<LinhVucHoatDong>
    {

    }
    public class LinhVucHoatDongRepository : RepositoryBase<LinhVucHoatDong>, ILinhVucHoatDongRepository
    {
        public LinhVucHoatDongRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
