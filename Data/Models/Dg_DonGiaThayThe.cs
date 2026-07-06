using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Dg_DonGiaThayThe")]
    public class Dg_DonGiaThayThe
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public int IdDonGia { get; set; }
        public int IdDonGiaThayThe { get; set; }
        public int? IdLoaiThayThe { get; set; }
    }
}
