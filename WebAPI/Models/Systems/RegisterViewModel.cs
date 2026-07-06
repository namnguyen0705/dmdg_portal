using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Web;
using DocumentFormat.OpenXml.Office2010.ExcelAc;

namespace WebAPI.Models.Systems
{
    public class RegisterViewModel
    {
        public RegisterViewModel()
        {
           
        }
        [Required(ErrorMessage = "Tên không được để trống")]
        public string FullName { set; get; }

        //[MinLength(3, ErrorMessage = "Tài khoản yêu cầu từ 3 ký tự, viết liền, không dấu")]
        //[Required(ErrorMessage = "Tài khoản không được để trống")]
        public string UserName { set; get; }

        [Required(ErrorMessage = "Mật khẩu không được để trống")]
        [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        [RegularExpression(@"^(?=.{6,}$)(?=.*?[a-z])(?=.*?[A-Z])(?=.*?[0-9])(?=.*?\W).*$", ErrorMessage = "Mật khẩu yêu cầu ít nhất 6 ký tự gồm chữ hoa, chữ thường, ký tự đặc biệt.")]
        public string Password { set; get; }

        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Nhắc lại mật khẩu không được để trống")]
        [Compare("Password", ErrorMessage = "Mật khẩu không trùng nhau.")]       
        public string PasswordConfirmed { set; get; }

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Địa chỉ email không đúng.")]
        public string Email { set; get; }

        public string Address { set; get; }
        public string Avatar { set; get; }
        public bool? Gender { get; set; }
        [Required(ErrorMessage = "Bạn cần nhập điện thoại.")]
        [MinLength(10, ErrorMessage ="Tối thiểu 10 số")]
        [MaxLength(11,ErrorMessage ="Tối đa 11 số")]
        public string PhoneNumber { set; get; }
        public string NguoiDaiDien { set; get; }
        //[DisplayName("Ngày sinh")]
        //[DataType(DataType.Date)]
        //[DisplayFormat(DataFormatString = @"{0:dd\/MM\/yyyy}", ApplyFormatInEditMode = true)]
        //public DateTime? BirthDay { set; get; }

        public bool IsToChucCaNhan { set; get; }

        [Required(ErrorMessage = "CMT/CCCD/HC không được để trống")]
        public string SoChungMinhThu { set; get; }
        [DisplayName("Ngày cấp")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = @"{0:dd\/MM\/yyyy}", ApplyFormatInEditMode = true)]

        [Required(ErrorMessage = "Ngày cấp không được để trống")]
        public DateTime? NgayCap { set; get; }

        [Required(ErrorMessage = "Nơi cấp không được để trống")]
        public string NoiCap { set; get; }
        public string Fax { set; get; }
        public string NewSoChungMinhThu { get; set; }
        public DateTime? NewNgayCap { set; get; }
        [EmailAddress(ErrorMessage = "Địa chỉ email không đúng.")]
        public string EmailNguoiDaiDien { set; get; }
        public int ThoiHanTaiKhoan { set; get; }

        [Required(ErrorMessage = "Yêu cầu ảnh CMT/CCCD mặt trước")]
        public HttpPostedFileBase AnhCmndMatTruoc { set; get; }

        [Required(ErrorMessage = "Yêu cầu ảnh CMT/CCCD mặt sau")]
        public HttpPostedFileBase AnhCmndMatSau { set; get; }

        //[Required(ErrorMessage = "Yêu cầu tệp tin đính kèm")]
        public HttpPostedFileBase TapTinDinhKem { set; get; }

        public HttpPostedFileBase FileAvatar { set; get; }
        public List<PhanMemViewModel> PhanMems { set; get; }
        public IEnumerable<TinhAppViewModel> PhamVi { set; get; }
        public IEnumerable<LinhVucHoatDongViewModel> LinhVucHoatDong { get; set; }
        public List<PortalContactDetailViewModel> DieuKhoan { get; set; }
        [Required(ErrorMessage = "Ngày sinh không được để trống")]
        public DateTime? BirthDay { get; set; }
        public string PhamViDiaDiem { get; set; }
        public int? IdLinhVucHoatDong { get; set; }

        //[Required(ErrorMessage = "Không được để trống thông tin.")]
        public string ChucVuNguoiDaiDien { get; set; }
        //[Required(ErrorMessage = "Không được để trống thông tin.")]
        public string HoTenNguoiQuanLy { get; set; }
        //[Required(ErrorMessage = "Không được để trống thông tin.")]
        public string ChucVuNguoiQuanLy { get; set; }
        //[Required(ErrorMessage = "Không được để trống thông tin.")]
        public string DonViPhongBan { get; set; }
        //[Required(ErrorMessage = "Bạn cần nhập điện thoại.")]
        //[MinLength(10, ErrorMessage = "Tối thiểu 10 số")]
        //[MaxLength(11, ErrorMessage = "Tối đa 11 số")]
        public string DienThoaiNguoiQuanLy { get; set; }
    }
}