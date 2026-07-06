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
    public class PhanMem: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        [MaxLength(50)]
        public string Ma { set; get; }
        public string Ten { set; get; }
        public virtual ICollection<AppUserPhanMem> AppUserPhanMems { set; get; }
        public virtual ICollection<YeuCauThayDoiPhanMem> YeuCauThayDoiPhanMems { set; get; }
    }
}
