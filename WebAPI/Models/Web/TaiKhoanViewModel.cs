using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebAPI.Models.Web
{
    public class TaiKhoanViewModel
    {
        [Required(ErrorMessage = "Bạn cần nhập họ và tên.")]
        public string FullName { set; get; }

        [Required(ErrorMessage = "Bạn cần nhập tên đăng nhập.")]
        public string UserName { set; get; }

        [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        public string Password { set; get; }
        [DataType(DataType.Password)]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "Mật khẩu không trùng nhau.")]
        public string EmailConfirmed { set; get; }

        [Required(ErrorMessage = "Bạn cần nhập email.")]
        [EmailAddress(ErrorMessage = "Địa chỉ email không đúng.")]
        public string Email { set; get; }

        public string Address { set; get; }
        public bool? Gender { get; set; }
        public string PhoneNumber { set; get; }
        [DisplayName("Ngày sinh")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = @"{0:dd\/MM\/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? BirthDay { set; get; }

        public bool IsToChucCaNhan { set; get; }
        public string SoChungMinhThu { set; get; }
        [DisplayName("Ngày cấp")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? NgayCap { set; get; }
        public string NguoiDaiDien { set; get; }
        public string NoiCap { set; get; }
        public string Fax { set; get; }
        public string DanhMucNoiDung { set; get; }
        public bool IsNhanThongTinSoLieu { set; get; }
        public bool IsKhaiThacQuaInternet { set; get; }
        [DisplayName("Khai thác từ ngày")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = @"{0:dd\/MM\/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? KhaiThacTuNgay { set; get; }
        [DisplayName("Khai thác đến ngày")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = @"{0:dd\/MM\/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime? KhaiThacDenNgay { set; get; }
        public bool IsNhanTrucTiep { set; get; }
        public bool IsNhanQuaCongVan { set; get; }
        public bool IsNhanQuaBuiDien { set; get; }
        public bool IsNhanQuaFax { set; get; }
        public bool IsNhanQuaEmail { set; get; }
        public string PrintNoiDung { set; get; }
        public string Skype { set; get; }
        public string Facebook { set; get; }
        public string Twitter { set; get; }
        public string Avatar { get; set; }
        public string ChucVuNguoiDaiDien { get; set; }
        public string EmailNguoiDaiDien { get; set; }
        public string HoTenNguoiQuanLy { get; set; }
        public string DonViPhongBan { get; set; }
        public string ChucVuNguoiQuanLy { get; set; }
        public string DienThoaiNguoiQuanLy { get; set; }
        public string PhamViDiaDiem { get; set; }
        public int? IdLinhVucHoatDong { get; set; }
        [AllowHtml]
        public string GioiThieu { set; get; }
        public string TenPM { set; get; }
        public int? ThoiHanTaiKhoan { set; get; }
        public DateTime? NgayKichHoat { set; get; }
        public DateTime? NgayHetHan { set; get; }
        public int? IdTinh { set; get; }

        public List<HttpPostedFileBase> TapTins { set; get; }
        public IEnumerable<TinhAppViewModel> PhamVi { set; get; }
        public IEnumerable<LinhVucHoatDongViewModel> LinhVucHoatDong { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Bạn cần nhập email.")]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }
    }

    public class ResetPasswordViewModel
    {
        [Required(ErrorMessage = "Bạn cần nhập email.")]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; }
        public string Id { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        [RegularExpression(@"^(?=.{6,}$)(?=.*?[a-z])(?=.*?[A-Z])(?=.*?[0-9])(?=.*?\W).*$", ErrorMessage = "Mật khẩu yêu cầu ít nhất 6 ký tự gồm chữ hoa, chữ thường, ký tự đặc biệt.")]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Nhắc lại mật khẩu không được để trống")]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "Mật khẩu không trùng nhau.")]
        public string ConfirmPassword { get; set; }

        public string Code { get; set; }
    }
}