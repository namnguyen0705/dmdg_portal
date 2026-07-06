using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Web
{
    public class PostDetailViewModel
    {
        public PostDetailViewModel()
        {
            PostCategory = new PortalPostCategoryViewModel();
            Post = new PortalPostViewModel();
            RelatedPosts = new List<PortalPostViewModel>();
            ListComments = new List<PortalCommentViewModel>();
        }
        public PortalPostCategoryViewModel PostCategory { set; get; }
        public PortalPostViewModel Post { set; get; }
        public List<PortalPostViewModel> RelatedPosts { set; get; }
        public List<PortalCommentViewModel> ListComments { set; get; }
        public int TotalComment { set; get; }
    }
}