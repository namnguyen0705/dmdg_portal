using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Web
{
    public class PageLibraryDetailViewModel
    {
        public PageLibraryDetailViewModel()
        {
            PortalLibrary = new PortalLibraryViewModel();
            PortalLibraryDetails = new List<PortalLibraryDetailViewModel>();
            RelatedPosts = new List<PortalLibraryViewModel>();
            ListComments = new List<PortalCommentViewModel>();
        }
        public PortalLibraryViewModel PortalLibrary { set; get; }
        public List<PortalLibraryDetailViewModel> PortalLibraryDetails { set; get; }
        public List<PortalLibraryViewModel> RelatedPosts { set; get; }
        public List<PortalCommentViewModel> ListComments { set; get; }
        public int TotalComment { set; get; }
    }
}