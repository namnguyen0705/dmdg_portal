using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface ISendMailHistoryRepository: IRepository<SendMailHistory>
    {

    }
    public class SendMailHistoryRepository: RepositoryBase<SendMailHistory>, ISendMailHistoryRepository
    {
        public SendMailHistoryRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
