using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface ITuNhayCamRepository : IRepository<TuNhayCam> { }

    public class TuNhayCamRepository: RepositoryBase<TuNhayCam>, ITuNhayCamRepository
    {
        public TuNhayCamRepository(IDbFactory dbFactory): base(dbFactory)
        {

        }
    }
}
