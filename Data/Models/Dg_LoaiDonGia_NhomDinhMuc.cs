using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("Dg_LoaiDonGia_NhomDinhMuc")]
    public class Dg_LoaiDonGia_NhomDinhMuc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IDLoaiDonGiaNhomDinhMuc { get; set; }

        public int IDLoaiDonGia { get; set; }

        public int IDNhomDinhMuc { get; set; }

        public string MoTa { get; set; }
    }
}
