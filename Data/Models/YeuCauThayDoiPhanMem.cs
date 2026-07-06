using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class YeuCauThayDoiPhanMem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        public int IdYeuCau { set; get; }
        public int IdPhanMem { set; get; }
        [ForeignKey("IdYeuCau")]
        public virtual YeuCauThayDoi YeuCauThayDoi { set; get; }
        [ForeignKey("IdPhanMem")]
        public virtual PhanMem PhanMem { set; get; }
    }
}
