using System;
using System.Collections.Generic;

namespace WebAPI.Models.Systems
{
    public class AppUserViewModel
    {
        public string Id { set; get; }
        public string FullName { set; get; }
        public string BirthDay { set; get; }
        public string Email { set; get; }
        public string Password { set; get; }
        public string UserName { set; get; }
        public string Address { get; set; }
        public string PhoneNumber { set; get; }
        public string Avatar { get; set; }
        public bool Status { get; set; }
        public string CreatedDate { set; get; }
        public string Gender { get; set; }
        public bool IsSystem { set; get; }
        public bool IsToChucCaNhan { set; get; }
        public string SoChungMinhThu { set; get; }
        public string NgayCap { set; get; }
        public string NoiCap { set; get; }
        public string Fax { set; get; }
        public string DanhMucNoiDung { set; get; }
        public bool IsNhanThongTinSoLieu { set; get; }
        public bool IsKhaiThacQuaInternet { set; get; }
        public string KhaiThacTuNgay { set; get; }
        public string KhaiThacDenNgay { set; get; }
        public bool IsNhanTrucTiep { set; get; }
        public bool IsNhanQuaCongVan { set; get; }
        public bool IsNhanQuaBuiDien { set; get; }
        public bool IsNhanQuaFax { set; get; }
        public bool IsNhanQuaEmail { set; get; }
        public string AnhCmndMatTruoc { set; get; }
        public bool IsTaiXuatFile { set; get; }
        public bool IsTaoBVDienDan { set; get; }
        public bool IsThongTinDuAn { set; get; }
        public bool IsDoanhNghiepBG { get; set; }
        public bool IsExcel { get; set; }
        public string AnhCmndMatSau { set; get; }
        public string TapTinDinhKem { set; get; }

        public ICollection<string> Roles { get; set; }
        public virtual ICollection<AppUserWebViewModel> AppUserWebs { set; get; }
    }
}