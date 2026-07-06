using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Web
{
    public class HomeViewModel
    {
        public HomeViewModel()
        {
            PostCategories = new List<PortalPostCategoryViewModel>();
            LastPosts = new List<PortalPostViewModel>();
            HotPosts = new List<PortalPostViewModel>();
            HomePots = new List<PortalPostViewModel>();
            ListLinkWebs = new List<PortalLinkWebViewModel>();
            ListLibraries = new List<PortalLibraryViewModel>();
            ListDocuments = new List<PortalDocumentViewModel>();
            ListGiaThiTruongs = new List<GiaThiTruongHome>();
        }
        public List<PortalPostCategoryViewModel> PostCategories { set; get; }
        public List<PortalPostViewModel> LastPosts { set; get; }
        public List<PortalPostViewModel> HotPosts { set; get; }
        public List<PortalPostViewModel> HomePots { set; get; }
        public List<PortalLinkWebViewModel> ListLinkWebs { set; get; }
        public List<PortalLibraryViewModel> ListLibraries { set; get; }
        public List<PortalDocumentViewModel> ListDocuments { set; get; }
        public List<GiaThiTruongHome> ListGiaThiTruongs { set; get; }
    }

    public class GiaThiTruongHome
    {
        public int Id { set; get; }
        public string Name { set; get; }
        public string Image { set; get; }

        public int IdUrl { set; get; }
    }
}