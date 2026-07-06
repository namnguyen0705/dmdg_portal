using Common;
using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace Data.Repositories
{
    public interface ICoQuanBanHanhRepository : IRepository<PortalCoQuanBanHanh>
    {
        PortalCoQuanBanHanh GetByID(int id);
    }

    public class CoQuanBanHanhRepository : RepositoryBase<PortalCoQuanBanHanh>, ICoQuanBanHanhRepository
    {
        public CoQuanBanHanhRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }

        public PortalCoQuanBanHanh GetByID(int id)
        {
            var query = DbContext.PortalCoQuanBanHanhs.Where(b => b.Id == id)
                       .Include(b => b.ListLoaiVanBans);
            return query.FirstOrDefault();
        }
    }
}
