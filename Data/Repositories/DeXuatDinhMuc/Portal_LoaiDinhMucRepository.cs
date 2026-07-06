using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories.DeXuatDinhMuc
{
    public interface IPortal_LoaiDinhMucRepository : IRepository<Portal_LoaiDinhMuc>
    {
    }

    public class Portal_LoaiDinhMucRepository : RepositoryBase<Portal_LoaiDinhMuc>, IPortal_LoaiDinhMucRepository
    {
        public Portal_LoaiDinhMucRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
