using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Abstract;

namespace Data.Models
{
    public class YeuCauThayDoi: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        public string IdUser { set; get; }
        public string NoiDung { set; get; }
        public string Ten { set; get; }
        public virtual ICollection<YeuCauThayDoiPhanMem> YeuCauThayDoiPhanMems { set; get; }
        [ForeignKey("IdUser")]
        public virtual AppUser AppUser { set; get; }
    }
}
