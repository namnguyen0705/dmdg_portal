using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Web
{
    public class HeaderViewModel
    {
        public PortalSlideViewModel Slide { set; get; }
        public PortalContactDetailViewModel ContactDetail { set; get; }
        public List<PortalMenuViewModel> Menus { set; get; }
        public string BGFooter { set; get; }
    }
}