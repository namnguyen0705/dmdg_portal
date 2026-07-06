using Common;
using Data.Infrastructure;
using Data.Models;
using System.Collections.Generic;
using System.Linq;

namespace Data.Repositories
{

    public interface IThongBaoRepository : IRepository<ThongBao>
    {
        IEnumerable<ThongBaoDto> GetThongBaoChuaDoc(string uID);
        IEnumerable<ThongBaoDto> GetThongBaoTheoUser(string uID);
    }
    public class ThongBaoRepository : RepositoryBase<ThongBao>, IThongBaoRepository
    {
        public ThongBaoRepository(IDbFactory dbFactory) : base(dbFactory)
        {

        }

        public IEnumerable<ThongBaoDto> GetThongBaoChuaDoc(string uID)
        {
            var query = from tb in DbContext.ThongBaos
                        join tbu in DbContext.ThongBaoUsers on tb.Id equals tbu.ThongBaoId
                        join u in DbContext.Users on tbu.UserId equals u.Id
                        join uc in DbContext.Users on tb.CreatedBy equals uc.Id
                        where tbu.UserId == uID && tbu.HasRead == false
                        orderby tb.CreatedDate descending
                        select new ThongBaoDto()
                        {
                            Id = tb.Id,
                            Title = tb.Title,
                            Content = tb.Content,
                            CreatedBy = tb.CreatedBy,
                            CreatedDate = tb.CreatedDate,
                            Link = tb.Link,
                            Status = tb.Status,
                            TenUser = uc.FullName
                        };
            return query;
        }

        public IEnumerable<ThongBaoDto> GetThongBaoTheoUser(string uID)
        {
            var query = from tb in DbContext.ThongBaos
                        join tbu in DbContext.ThongBaoUsers on tb.Id equals tbu.ThongBaoId
                        join u in DbContext.Users on tbu.UserId equals u.Id
                        join uc in DbContext.Users on tb.CreatedBy equals uc.Id
                        where tbu.UserId == uID
                        orderby tb.CreatedDate descending
                        select new ThongBaoDto()
                        {
                            Id = tb.Id,
                            Title = tb.Title,
                            Content = tb.Content,
                            CreatedBy = tb.CreatedBy,
                            CreatedDate = tb.CreatedDate,
                            Link = tb.Link,
                            Status = tb.Status,
                            TenUser = uc.FullName,// "Hệ thống",
                            HasRead = tbu.HasRead
                        };
            return query;
        }
    }
}
