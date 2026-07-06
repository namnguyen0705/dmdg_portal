using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface IPortalDocumentTapTinRepository: IRepository<Portal_DocumentTapTin>
    {

    }
    public class PortalDocumentTapTinRepository: RepositoryBase<Portal_DocumentTapTin>, IPortalDocumentTapTinRepository
    {
        public PortalDocumentTapTinRepository(IDbFactory dbFactory): base(dbFactory)
        {

        }
    }
}
