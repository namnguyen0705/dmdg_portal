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
    public class Portal_CongViecDinhMuc_NSMVaTBTC : Portal_CongViecDinhMuc
    {
        public int? ParentId { get; set; }
        [ForeignKey("ParentId")]
        public virtual Portal_CongViecDinhMuc_NSMVaTBTC Parent { get; set; }
        [MaxLength(500)]
        [Display(Name = "Máy/thiết bị thi công sử dụng")]
        public string MayThiBiThiCongSuDung { get; set; }
    }
}
