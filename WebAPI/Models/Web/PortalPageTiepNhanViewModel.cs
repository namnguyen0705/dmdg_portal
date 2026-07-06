using System;
using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.Infrastructure.Core;

namespace WebAPI.Models.Web
{
    public class PortalPageTiepNhanViewModel
    {
        public PortalPageTiepNhanViewModel()
        {
            TreePostCategory = new List<TreePortalGTTCategoryViewModel>();
            TiepNhan = new PortalFormTiepNhanViewModel();
        }
        public List<TreePortalGTTCategoryViewModel> TreePostCategory { set; get; }
        public PortalFormTiepNhanViewModel TiepNhan { set; get; }
    }
}