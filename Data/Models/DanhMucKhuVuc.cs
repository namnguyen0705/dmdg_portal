using Data.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("DanhMucKhuVucs")]
    public class DanhMucKhuVuc : Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDDanhMucKhuVuc { get; set; }

        public string Ma { get; set; }

        public string Ten { get; set; }
    }
}
