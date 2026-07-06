using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Web
{
    public class RightViewModel
    {
        public RightViewModel()
        {
            LinkWebs = new List<PortalLinkWebViewModel>();
        }
        public List<PortalLinkWebViewModel> LinkWebs { set; get; }
        public int SoTruyCapHomNay { set; get; }
        public int TongSoTruyCap { set; get; }
    }
}