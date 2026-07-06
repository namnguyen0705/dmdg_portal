using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Infrastructure;
using Data.Models.DienDan;

namespace Data.Repositories.DienDan
{
    public interface ILikeRepository : IRepository<Like>
    {
    }

    public class LikeRepository : RepositoryBase<Like>, ILikeRepository
    {
        public LikeRepository(IDbFactory dbFactory) : base(dbFactory)
        {
        }
    }
}
