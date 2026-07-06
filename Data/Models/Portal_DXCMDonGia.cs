using Data.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Data.Models
{
    public class Portal_DXCMDonGia : Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Ma { get; set; }
        public string Ten { get; set; }
        public string NoiDung { get; set; }
        public string GhiChu { get; set; }
        public string CongViecLienQuan { get; set; }
        public string MaCha { get; set; }

        public int? IdDonGia { get; set; }
        [ForeignKey("IdDonGia")]
        public virtual Portal_DXDonGia Portal_DXDonGia { set; get; }

        public int? ParentId { get; set; }
        [ForeignKey("ParentId")]
        public virtual Portal_DXCMDonGia Portal_DXCMDonGiaCha { set; get; }
    }
}
