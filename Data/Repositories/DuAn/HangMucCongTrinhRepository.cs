using Data.Infrastructure;
using Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Repositories.DuAn
{
    public interface IHangMucCongTrinhRepository : IRepository<HangMucCongTrinh>
    {

    }
    public class HangMucCongTrinhRepository : RepositoryBase<HangMucCongTrinh>,IHangMucCongTrinhRepository
    {
        public HangMucCongTrinhRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }
    }
}
