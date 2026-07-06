using System;
using Common.Enums;

namespace WebAPI.Models
{
    public class PortalPostCommon
    {
        public int Id { set; get; }
        public string Name { set; get; }
        public string Alias { set; get; }
        public int CategoryId { set; get; }
        public string Image { set; get; }
        public string Description { set; get; }
        public string Content { set; get; }
        public bool? HomeFlag { set; get; }
        public bool? HotFlag { set; get; }
        public int? ViewCount { set; get; }
        public string MetaKeyword { set; get; }
        public string CreatedBy { set; get; }
        public DateTime? CreatedDate { set; get; }
        public string MetaDescription { set; get; }
        public string Tags { set; get; }
        public bool Status { set; get; }
        public HienThiEnum? HienThi { set; get; }
        public bool? isViPham { get; set; }
        public string PublicBy { set; get; }
        public DateTime? PublicDate { set; get; }
        public string NguoiTao { set; get; }
        public string NguoiDuyet { set; get; }
    }
}