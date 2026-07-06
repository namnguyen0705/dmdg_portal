using Common;
using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface IPortalDocumentThayTheRepository : IRepository<PortalDocumentThayThe>
    {
        IEnumerable<PortalDocumentThayTheCommon> GetDanhSachVanBanThayThe(int id);
    }
    public class PortalDocumentThayTheRepository: RepositoryBase<PortalDocumentThayThe>, IPortalDocumentThayTheRepository
    {
        public PortalDocumentThayTheRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }

        public IEnumerable<PortalDocumentThayTheCommon> GetDanhSachVanBanThayThe(int id)
        {
            var query = (from ur in DbContext.PortalDocumentThayThes
                         join r in DbContext.PortalDocuments on ur.IdVanBanThayThe equals r.Id
                         where ur.IdVanBan == id
                         select new PortalDocumentThayTheCommon() {
                            Id = ur.Id,
                             IdVanBan = ur.IdVanBan,
                             Name = r.Name,
                             IdVanBanThayThe = ur.IdVanBanThayThe,
                             IdLoaiThayThe = ur.IdLoaiThayThe
                         });
            return query;
        }
    }
}
