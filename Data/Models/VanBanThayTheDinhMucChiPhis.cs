using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("VanBanThayTheDinhMucChiPhis")]
    public class VanBanThayTheDinhMucChiPhis
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int IdDinhMuc { get; set; }
        public int? LoaiDinhMuc { get; set; }
        public int IdThayThe { get; set; }
        public int? LoaiThayThe { get; set; }
    }
}
