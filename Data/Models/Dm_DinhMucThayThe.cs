using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Dm_DinhMucThayThe")]
    public class Dm_DinhMucThayThe
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int IdDinhMuc { get; set; }
        public int IdDinhMucThayThe { get; set; }
        public int? IdLoaiThayThe { get; set; }
    }
}
