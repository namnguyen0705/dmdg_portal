using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Web
{
    public class PostDetailGTTViewModel
    {
        public PostDetailGTTViewModel()
        {
            TreePostCategory = new List<TreePortalGTTCategoryViewModel>();
            Post = new GTTDetailCommon();
            RelatedPosts = new List<GTTDetailCommon>();
        }
        public List<TreePortalGTTCategoryViewModel> TreePostCategory { set; get; }
        public GTTDetailCommon Post { set; get; }
        public List<GTTDetailCommon> RelatedPosts { set; get; }
    }
}