using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Infrastructure;
using Data.Models;

namespace Data.Repositories
{
    public interface IDocumentCategoryRepository : IRepository<PortalDocumentCategory>
    {
    }

    public class DocumentCategoryRepository : RepositoryBase<PortalDocumentCategory>, IDocumentCategoryRepository
    {
        public DocumentCategoryRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
