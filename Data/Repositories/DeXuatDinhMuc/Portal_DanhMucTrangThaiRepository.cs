using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories.DeXuatDanhMucTrangThai
{
    public interface IPortal_DanhMucTrangThaiRepository : IRepository<Portal_DanhMucTrangThaiDinhMuc>
    {
    }

    public class Portal_DanhMucTrangThaiRepository : RepositoryBase<Portal_DanhMucTrangThaiDinhMuc>, IPortal_DanhMucTrangThaiRepository
    {
        public Portal_DanhMucTrangThaiRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
