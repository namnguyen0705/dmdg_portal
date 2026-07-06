using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.Infrastructure.Core;

namespace WebAPI.Models.Web
{
    public class PostPageViewModel
    {
        public PostPageViewModel()
        {
            PostCategory = new PortalPostCategoryViewModel();
            Posts = new PaginationSet<PortalPostViewModel>();
            ListPostHot = new List<PortalPostViewModel>();
            GroupPost = new List<PostGroup>();
        }
        public PortalPostCategoryViewModel PostCategory { set; get; }
        public PaginationSet<PortalPostViewModel> Posts { set; get; }
        public List<PortalPostViewModel> ListPostHot { set; get; }
        public List<PostGroup> GroupPost { set; get; }
    }

    public class PostGroup
    {
        public int ID { set; get; }
        public string Ten { set; get; }
        public string Url { set; get; }
        public List<PortalPostViewModel> ListPost { set; get; }
    }
    
}