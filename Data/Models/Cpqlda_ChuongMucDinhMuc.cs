using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Cpqlda_ChuongMucDinhMuc")]
    public class Cpqlda_ChuongMucDinhMuc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDChuongMucDinhMuc { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }

        public int? IDParent { get; set; }

        public string MoTa { get; set; }

        public int? IDDinhMuc { get; set; }
    }
}
