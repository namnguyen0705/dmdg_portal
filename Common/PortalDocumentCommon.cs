using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class PortalDocumentCommon
    {
        public int Id { set; get; }
        public int? IdCategory { set; get; }
        public int? IdCoQuanBanHanh { set; get; }
        public int? IdThayTheVanBan { set; get; }
        public string Name { set; get; }
        public string Code { set; get; }
        public DateTime? DateIssued { set; get; }
        public string Signer { set; get; }
        public string TenLoaiVanBan { set; get; }
        public string TenCoQuan { set; get; }
        public string AgencyIssued { set; get; }
        public DateTime? EffectiveDate { set; get; }
        public DateTime? PublicDate { set; get; }
        public string PublicBy { set; get; }
        public string Alias { set; get; }
        public string FilePath { set; get; }
        public string Description { set; get; }
        public string Content { set; get; }
        public string Source { set; get; }
        public int TinhTrang { set; get; }
        public bool Status { set; get; }
        public string ToChucCaNhan { get; set; }
        public string NguoiTao{ get; set; }
        public string NguoiDuyet { get; set; }
        public string CreatedBy { set; get; }
        public DateTime? CreatedDate { set; get; }
    }
}
