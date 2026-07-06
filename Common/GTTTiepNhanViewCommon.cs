using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class GTTTiepNhanViewCommon
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime? ThoiDiemBaoGia { get; set; }
        public DateTime? ThoiHanBaoGia { get; set; }
        public int? TrangThai { get; set; }
        public string FilePath { get; set; }
        public string FullName { get; set; }
        public string NguoiDaiDien { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Content { get; set; }
        public string DiaDiemBaoGia { get; set; }
        public string Avatar { get; set; }
        public string ToChucBaoGia { get; set; }
        public string AvatarDonVi { get; set; }
        public DateTime? CreatedDate { set; get; }
        public string CreatedBy { set; get; }
        public DateTime? UpdatedDate { set; get; }
        public string UpdatedBy { set; get; }
        public string NguoiGui { set; get; }
        public string NguoiDuyet { set; get; }
    }
}
