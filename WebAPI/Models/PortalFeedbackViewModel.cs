using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Data.Models;

namespace WebAPI.Models
{
    public class PortalFeedbackViewModel
    {
        public int Id { set; get; }

        [StringLength(250)]
        [Required(ErrorMessage ="Tên không được để trống")]
        public string Name { set; get; }

        [StringLength(250)]
        [Required(ErrorMessage ="Email không được để trống")]
        [EmailAddress(ErrorMessage = "Nhập lại email")]
        public string Email { set; get; }
        [StringLength(128)]
        public string Phone { set; get; }
        public int? MucDongGop { set; get; }
        [Required(ErrorMessage = "Tiêu đề không được để trống")]
        public string Subject { set; get; }
        [Required(ErrorMessage = "Nội dung không được để trống")]
        [AllowHtml]
        public string Message { set; get; }

        public DateTime CreatedDate { set; get; }

        public bool Status { set; get; }
        public bool isView { get; set; }

        public string UserId { get; set; }
        public string UserName { get; set; }
        
        public string Content { get; set; }
        public DateTime? ReplyDate { set; get; }
    }
}