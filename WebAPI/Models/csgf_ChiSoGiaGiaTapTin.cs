using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAPI.Models
{
    public class csgf_ChiSoGiaTapTin
    {
        public int Id { get; set; }

        public int IDChiSoGia { get; set; }

        public string TapTin { get; set; }

        public string TenTapTin { get; set; }

        public string DungLuongTapTin { get; set; }
        public DateTime? CreatedDate { set; get; }
        [MaxLength(128)]
        public string CreatedBy { set; get; }
        public DateTime? UpdatedDate { set; get; }
        [MaxLength(128)]
        public string UpdatedBy { set; get; }
        public bool Status { set; get; }
        public bool Delete { set; get; }
    }
}
