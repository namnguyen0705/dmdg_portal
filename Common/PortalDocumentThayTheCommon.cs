using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class PortalDocumentThayTheCommon
    {
        public int Id { get; set; }
        public int IdVanBan { get; set; }
        public string Name { get; set; }
        public int IdVanBanThayThe { get; set; }
        public int? IdLoaiThayThe { get; set; }
    }

    public class DinhMucThayTheCommon
    {
        public int Id { get; set; }
        public int IdDinhMuc { get; set; }
        public string Name { get; set; }
        public int IdDinhMucThayThe { get; set; }
        public int? IdLoaiThayThe { get; set; }
    }

    public class DonGiaThayTheCommon
    {
        public int Id { get; set; }
        public int IdDonGia { get; set; }
        public string Name { get; set; }
        public int IdDonGiaThayThe { get; set; }
        public int? IdLoaiThayThe { get; set; }
    }
}
