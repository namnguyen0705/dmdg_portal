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
    public class Portal_CongViecDinhMuc_DuToanXayDung : Portal_CongViecDinhMuc
    {
        public int? ParentId { get; set; }
        [ForeignKey("ParentId")]
        public virtual Portal_CongViecDinhMuc_DuToanXayDung Parent { get; set; }
        [MaxLength(500)]
        [Display(Name = "Thành phần hao phí")]
        public string ThanhPhanHaoPhi { get; set; }
        [MaxLength(500)]
        [Display(Name = "Tên công tác")]
        public string TenCongTac { get; set; }
    }
}
