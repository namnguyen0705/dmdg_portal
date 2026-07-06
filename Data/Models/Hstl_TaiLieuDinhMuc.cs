using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Hstl_TaiLieuDinhMuc")]
    public class Hstl_TaiLieuDinhMuc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDTaiLieuDinhMuc { get; set; }

        public int IDDinhMuc { get; set; }

        public int IDTaiLieu { get; set; }
    }
}
