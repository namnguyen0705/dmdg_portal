using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class GTTViewCommon
    {
        public int Id { get; set; }
        public int Order { get; set; }
        public string Name { get; set; }
        public DateTime? ThoiDiemBaoGia { get; set; }
        public DateTime? ThoiHanBaoGia { get; set; }
        public bool Status { get; set; }
        public string FilePath { get; set; }
        public string Description { get; set; }
        public string FullName { get; set; }
        public string NguoiDaiDien { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Content { get; set; }
        public int? IdCoQuanBanHanh { get; set; }
        public string Avatar { get; set; }
        public IEnumerable<PortalGTTNhomViewCommon> PortalGTTNhoms { get; set; }
        public string AvatarDonVi { get; set; }
        public string TenDonViBaoGia { get; set; }
        public DateTime? CreatedDate { set; get; }
        public string CreatedBy { set; get; }
        public string NguoiGui { set; get; }
    }


    public class GTTDetailCommon
    {
        public int Id { get; set; }
        public int Order { get; set; }
        public string Name { get; set; }
        public string Alias { get; set; }
        public DateTime? ThoiDiemBaoGia { get; set; }
        public DateTime? ThoiHanBaoGia { get; set; }
        public bool Status { get; set; }
        public string FilePath { get; set; }
        public string Description { get; set; }
        public string FullName { get; set; }
        public string NguoiDaiDien { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Content { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? NgayBanHanh { get; set; }
        public int? ViewCount { get; set; }
        public int? IdCoQuanBanHanh { get; set; }
        public string DonViBaoGia { get; set; }
        public string BaoGiaTai { get; set; }
        public IEnumerable<PortalGTTNhomViewCommon> PortalGTTNhoms { get; set; }
        public string AvatarDonVi { get; set; }
        public string TenDonViBaoGia { get; set; }
        public string TenFile { get; set; }
    }
    public class GTTPortalCommon
    {
        public int Id { get; set; }
        public string Alias { get; set; }
        public string Name { get; set; }
        public int Order { get; set; }
        public string FilePath { get; set; }
        public string Image { get; set; }
        public string Description { get; set; }
        public string Content { get; set; }
        public string SoHieu { get; set; }
        public DateTime? ThoiDiemBaoGia { get; set; }
        public DateTime? ThoiHanBaoGia { get; set; }
        public int? IdCoQuanBanHanh { get; set; }
        public string FullName { get; set; }
        public string NguoiDaiDien { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Avatar { get; set; }
        public List<int> PortalGTTNhoms { get; set; }
        public string AvatarDonVi { get; set; }
        public string TenDonViBaoGia { get; set; }
    }
}
