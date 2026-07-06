using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web;

namespace WebAPI.Models.Web
{
    public class PortalFormTiepNhanViewModel
    {
        public int Id { set; get; }
        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        public string Name { set; get; }
        [Required(ErrorMessage = "Thông tin không được để trống")]
        public string TenDonViBaoGia { get; set; }
        [Required(ErrorMessage = "Nội dung không được để trống")]        
        public string Content { set; get; }
        public string FilePath { set; get; }
        public string Avatar { get; set; }
        public string ThoiDiemBaoGia { set; get; }
        public string ThoiHanBaoGia { set; get; }
        [Required(ErrorMessage = "Chọn một tỉnh thành báo giá")]
        public string DiaDiemBaoGia { get; set; }

        [Required(ErrorMessage = "Chọn một file báo giá")]
        public HttpPostedFileBase TapTins { set; get; }

        public List<HttpPostedFileBase> TapTinsAvatar { get; set; }
        public virtual ICollection<PortalGTTNhomViewModel> PortalGTTNhoms { get; set; }

        public string CaptchaCode { get; set; }
    }
}