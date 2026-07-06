using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories
{
    public interface IFileMauDeXuatRepository : IRepository<FileMauDeXuat>
    {
    }
    public class FileMauDeXuatRepository: RepositoryBase<FileMauDeXuat>, IFileMauDeXuatRepository
    {
        public FileMauDeXuatRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
