using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.Infrastructure.Core;

namespace WebAPI.Models
{
    public class PortalMenuPhanQuyenViewModel
    {
        public PortalMenuPhanQuyenViewModel()
        {
            PortalMenu = new List<PortalMenuViewModel>();
        }
        public bool IsDeXuat { set; get; }
        public bool IsLapDuToan { set; get; }
        public List<PortalMenuViewModel> PortalMenu { set; get; }
        public string FullName { get; set; }
    }
}