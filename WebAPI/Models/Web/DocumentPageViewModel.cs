using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.Infrastructure.Core;

namespace WebAPI.Models.Web
{
    public class DocumentPageViewModel
    {
        public DocumentPageViewModel()
        {
            DocumentCategories = new List<PortalDocumentCategoryViewModel>();
            Document = new PaginationSet<PortalDocumentViewModel>();
            CoQuanBanHanhs = new List<PortalCoQuanBanHanhViewModel>();
        }

        public List<PortalDocumentCategoryViewModel> DocumentCategories { set; get; }
        public PaginationSet<PortalDocumentViewModel> Document { set; get; }
        public List<PortalCoQuanBanHanhViewModel> CoQuanBanHanhs { set; get; }
        public int? IdLoaiVanBan { set; get; }
        public int? IdCoQuanBanHanh { set; get; }
        public int? TinhTrang { set; get; }
        public int? NamBanHanh { set; get; }
        public List<int> NamBanHanhs { set; get; }
        public string TenVanban { set; get; }
        public bool isVanBanHoiDap { get; set; }
        public int? isLoai { get; set; }
    }
}