using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Data.Abstract;

namespace Data.Models
{
    public class CauHinhSite : Auditable
    { 
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        public string EmailKichHoat { set; get; }
        public string EmailDoiMatKhau { set; get; }
        public string EmailKichHoatThanhCong { set; get; }
        public string EmailTaiKhoanKhoa { set; get; }
        public string EmailNhanTin { set; get; }
        public string ThongBaoXacThuc { set; get; }
        public string GiaHanTaiKhoan { set; get; }
        public string SizeFileUpload { set; get; }
        public string EmailHeThong { set; get; }
        public string PasswordEmail { set; get; }
        public string TheTieuDe { set; get; }
        public string AnalyticCode { set; get; }
        public string SmtpHost { set; get; }
        public string SmtpPort { set; get; }
        public string AdminPass { set; get; }
    }
}
