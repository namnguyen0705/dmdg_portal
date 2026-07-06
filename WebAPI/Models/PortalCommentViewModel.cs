using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class PortalCommentViewModel
    {
        public int Id { set; get; }
        public int? IdPost { set; get; }
        public int? IdLibrary { set; get; }
        [MaxLength(128)]
        [Required(ErrorMessage = "Bạn cần nhập họ và tên.")]
        public string FullName { set; get; }
        [Required(ErrorMessage = "Bạn cần nhập nội dung bình luận.")]
        public string Content { set; get; }
        [MaxLength(128)]
        [EmailAddress(ErrorMessage = "Sai định dạng email")]
        [Required(ErrorMessage = "Bạn cần nhập địa chỉ email.")]
        public string Email { set; get; }
        public bool Status { set; get; }
        public DateTime? CreatedDate { set; get; }

        //add
        public string NamePost { set; get; }
        public bool? isViPham { get; set; }
    }
}