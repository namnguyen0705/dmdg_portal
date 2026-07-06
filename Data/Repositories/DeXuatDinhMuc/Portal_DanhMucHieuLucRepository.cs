using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories.DeXuatDinhMuc
{
    public interface IPortal_DanhMucHieuLucRepository : IRepository<Portal_DanhMucHieuLucDinhMuc>
    {
    }

    public class Portal_DanhMucHieuLucRepository : RepositoryBase<Portal_DanhMucHieuLucDinhMuc>, IPortal_DanhMucHieuLucRepository
    {
        public Portal_DanhMucHieuLucRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
