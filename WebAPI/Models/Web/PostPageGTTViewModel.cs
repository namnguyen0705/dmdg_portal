using Common;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.Infrastructure.Core;

namespace WebAPI.Models.Web
{
    public class PostPageGTTViewModel
    {
        public PostPageGTTViewModel()
        {
            TreePostCategory = new List<TreePortalGTTCategoryNewViewModel>();
            Posts = new PaginationSet<GTTPortalCommon>();
        }
        public List<TreePortalGTTCategoryNewViewModel> TreePostCategory { set; get; }
        public PaginationSet<GTTPortalCommon> Posts { set; get; }
        public IEnumerable<Dc_dmTinhViewModel> TinhThanhs { set; get; }

        public string BreCurrent { get; set; }
        public string BreParent { get; set; }
        public int? CategoryId { set; get; }
        public int? CategoryParentId { set; get; }
        public int? NamBanHanh { set; get; }
        public string Ten { set; get; }
        public string DonViBanHanh { set; get; }
    }

    public class TreePortalGTTCategoryViewModel{
        public PortalGTTCategoryViewModel PostCategory { set; get; }
        public List<PortalGTTCategoryViewModel> Childrens { set; get; }
    }

    public class TreePortalGTTCategoryNewViewModel
    {
        public PortalGTTCategoryNewViewModel PostCategory { set; get; }
        public List<PortalGTTCategoryNewViewModel> Childrens { set; get; }
    }
}