using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface IPortalSendEmailUserRepository: IRepository<PortalSendEmailUser>
    {

    }
    public class PortalSendEmailUserRepository: RepositoryBase<PortalSendEmailUser>, IPortalSendEmailUserRepository
    {
        public PortalSendEmailUserRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
