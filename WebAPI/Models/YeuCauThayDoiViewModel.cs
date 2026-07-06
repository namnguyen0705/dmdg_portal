using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebAPI.Models.Systems;

namespace WebAPI.Models
{
    public class YeuCauThayDoiViewModel
    {
        public int Id { set; get; }
        public string IdUser { set; get; }
        [AllowHtml]
        [Required(ErrorMessage = "Bạn cần nhập Yêu cầu")]
        public string NoiDung { set; get; }

        [Required(ErrorMessage = "Bạn cần nhập Tiêu đề")]
        public string Ten { set; get; }

        public bool Status { set; get; }
        public AppUserViewModel AppUser { set; get; }
        public List<PhanMemViewModel> PhanMemCus { set; get; }
        public List<PhanMemViewModel> PhanMems { set; get; }

        [Required(ErrorMessage = "Bạn cần chọn tập tin đính kèm")]
        public HttpPostedFileBase TapTinDinhKem { set; get; }
    }
}