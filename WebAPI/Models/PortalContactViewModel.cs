using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Data.Models;

namespace WebAPI.Models
{
    public class PortalContactViewModel
    {
        public int Id { set; get; }

        [StringLength(250)]
        [Required(ErrorMessage ="Tên không được để trống")]
        public string Name { set; get; }

        [StringLength(250)]
        [Required(ErrorMessage ="Email không được để trống")]
        [EmailAddress(ErrorMessage = "Sai định dạng email")]
        public string Email { set; get; }
        [StringLength(128)]
        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        public string Phone { set; get; }
        [StringLength(250)]
        public string Subject { set; get; }

        [StringLength(500)]
        public string Message { set; get; }

        public DateTime CreatedDate { set; get; }

        public bool Status { set; get; }
        public PortalContactDetailViewModel ContactDetail { set; get; }
        public bool isView { get; set; }

        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Content { get; set; }
        public DateTime? ReplyDate { set; get; }
    }
}