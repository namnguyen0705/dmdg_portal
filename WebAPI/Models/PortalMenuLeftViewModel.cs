using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using Common.Enums;
using WebAPI.Models.Web;

namespace WebAPI.Models
{
    public class PortalMenuLeftViewModel
    {
        public IEnumerable<PortalMenuViewModel> MenuTraCuu { set; get; }
        public List<TreePortalGTTCategoryViewModel> MenuGiaThiTruong { set; get; }

        public bool IsToChuc { get; set; }
        public bool IsThongTinDuAn { get; set; }
        public bool IsHopDong { get; set; }
        public bool IsDoanhNghiepBG { get; set; }
    }
}