using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using Common.Enums;

namespace WebAPI.Models
{
    public class PortalGTTViewModel
    {
        public int Id { set; get; }
        public string Name { set; get; }
        public string Alias { set; get; }
        public int Order { set; get; }
        public string FilePath { set; get; }
        public string Image { set; get; }
        public string ToChucBaoGia { set; get; }
        public string Description { set; get; }
        public string Content { set; get; }
        public string SoHieu { set; get; }
        public string DonViBaoGia { set; get; }
        public string NgayBanHanh { set; get; }
        public string ThoiHanBaoGia { set; get; }
        public string ThoiDiemBaoGia { set; get; }
        public int? IdCoQuanBanHanh { set; get; }
        public bool? HomeFlag { set; get; }
        public bool? HotFlag { set; get; }
        public int? ViewCount { set; get; }
        public string MetaKeyword { set; get; }
        public DateTime? CreatedDate { set; get; }
        public string MetaDescription { set; get; }
        public bool Status { set; get; }
        public HienThiEnum? HienThi { set; get; }
        public virtual ICollection<PortalGTTNhomViewModel> PortalGTTNhoms { get; set; }
        public string AvatarDonVi { get; set; }
    }
}