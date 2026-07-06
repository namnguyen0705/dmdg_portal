using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Systems
{
    public class DoiMatKhauViewModel
    {
        public string Id { set; get; }
        [Required(ErrorMessage = "Bạn cần nhập mật khẩu cũ.")]
        [Display(Name = "Mật khẩu cũ")]
        public string CurrentPassword { set; get; }

        [Required]
        [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        [RegularExpression(@"^(?=.{6,}$)(?=.*?[a-z])(?=.*?[A-Z])(?=.*?[0-9])(?=.*?\W).*$", ErrorMessage = "Mật khẩu yêu cầu ít nhất 6 ký tự gồm chữ hoa, chữ thường, ký tự đặc biệt.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Nhắc lại mật khẩu")]
        [Compare("Password", ErrorMessage = "Mật khẩu không trùng nhau.")]
        public string ConfirmPassword { get; set; }
    }
}