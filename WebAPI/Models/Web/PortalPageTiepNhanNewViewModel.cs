using System;
using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.Infrastructure.Core;

namespace WebAPI.Models.Web
{
    public class PortalPageTiepNhanNewViewModel
    {
        public PortalPageTiepNhanNewViewModel()
        {
            TreePostCategory = new List<TreePortalGTTCategoryNewViewModel>();
            TiepNhan = new PortalFormTiepNhanViewModel();
        }
        public List<TreePortalGTTCategoryNewViewModel> TreePostCategory { set; get; }
        public PortalFormTiepNhanViewModel TiepNhan { set; get; }

        public IEnumerable<Dc_dmTinhViewModel> TinhThanhs { set; get; }
    }
}