using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("AppUsers")]
    public class AppUser : IdentityUser
    {
        [MaxLength(256)]
        public string FullName { set; get; }

        [MaxLength(256)]
        public string Address { set; get; }

        public string Avatar { get; set; }

        public DateTime? BirthDay { set; get; }

        public bool Status { get; set; }

        public bool? Gender { get; set; }
        public bool IsSystem { set; get; }

        public bool Delete { set; get; }
        public DateTime? CreatedDate { set; get; }

        [MaxLength(256)]
        public string CreatedBy { set; get; }
        public string NguoiDaiDien { set; get; }
        public DateTime? UpdatedDate { set; get; }

        [MaxLength(256)]
        public string UpdatedBy { set; get; }

        public bool IsToChucCaNhan { set; get; }
        public string SoChungMinhThu { set; get; }
        public DateTime? NgayCap { set; get; }
        public string NoiCap { set; get; }
        public string Fax { set; get; }
        public string DanhMucNoiDung { set; get; }
        public bool IsNhanThongTinSoLieu { set; get; }
        public bool IsKhaiThacQuaInternet { set; get; }
        public bool IsNhanTrucTiep { set; get; }
        public bool IsNhanQuaCongVan { set; get; }
        public bool IsNhanQuaBuiDien { set; get; }
        public bool IsNhanQuaFax { set; get; }
        public bool IsNhanQuaEmail { set; get; }
        public DateTime? KhaiThacTuNgay { set; get; }
        public DateTime? KhaiThacDenNgay { set; get; }
        public string AnhCmndMatTruoc { set; get; }

        public string AnhCmndMatSau { set; get; }
        public string TapTinDinhKem { set; get; }
        public string Skype { set; get; }
        public string Facebook { set; get; }
        public string Twitter { set; get; }
        public string GioiThieu { set; get; }
        public int? ThoiHanTaiKhoan { set; get; }
        public bool IsTaiXuatFile { set; get; }
        public bool IsTaoBVDienDan { set; get; }
        public bool IsThongTinDuAn { set; get; }
        public bool IsHopDong { set; get; }
        public bool IsDoanhNghiepBG { get; set; }
        public bool IsQuanTriDinhMuc { get; set; }
        public bool IsQuanTriDonGia { get; set; }
        public bool IsQuanTriGia { get; set; }
        public bool IsQuanTriHopDong { get; set; }
        public bool IsQuanTriChiSoGia { get; set; }
        public bool IsQuanTriSuatVonDauTu { get; set; }
        public bool IsExcel { get; set; }
        public string Token { set; get; }

        public bool IsOnline { set; get; }
        public bool isBlocked { get; set; }
        public string PhamViDiaDiem { get; set; }
        public int? IdLinhVucHoatDong { get; set; }
        public string EmailNguoiDaiDien { get; set; }
        public virtual ICollection<AppUserPhanMem> AppUserPhanMems { set; get; }

        public virtual ICollection<AppUserWeb> AppUserWebs { set; get; }

        public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<AppUser> manager, string authenticationType)
        {
            // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
            var userIdentity = await manager.CreateIdentityAsync(this, authenticationType);
            // Add custom user claims here
            return userIdentity;
        }
        //public async Task<ClaimsIdentity> GenerateUserIdentityAsync(UserManager<AppUser> manager)
        //{
        //    // Note the authenticationType must match the one defined in CookieAuthenticationOptions.AuthenticationType
        //    var userIdentity = await manager.CreateIdentityAsync(this, DefaultAuthenticationTypes.ApplicationCookie);
        //    // Add custom user claims here
        //    return userIdentity;
        //}

        public string ChucVuNguoiDaiDien { get; set; }
        public string HoTenNguoiQuanLy { get; set; }
        public string ChucVuNguoiQuanLy { get; set; }
        public string DonViPhongBan { get; set; }
        public string DienThoaiNguoiQuanLy { get; set; }
    }
}