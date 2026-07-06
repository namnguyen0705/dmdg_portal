using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Web
{
    public class DocumentDetailViewModel
    {
        public DocumentDetailViewModel()
        {
            PortalDocument = new PortalDocumentViewModel();
            RelatedDocuments = new List<PortalDocumentViewModel>();
            PortalDocumentsTapTin = new List<PortalDocumentTapTinViewModel>();
            VanBanDuocThayThe = new List<PortalDocumentViewModel>();
            VanBanThayThe = new List<PortalDocumentViewModel>();
        }
        public PortalDocumentViewModel PortalDocument { set; get; }
        public List<PortalDocumentViewModel> RelatedDocuments { set; get; }
        public List<PortalDocumentTapTinViewModel> PortalDocumentsTapTin { get; set; }
        public List<PortalDocumentViewModel> VanBanDuocThayThe { get; set; }
        public List<PortalDocumentViewModel> VanBanThayThe { get; set; }
        public bool isVanBanThayThe { get; set; }
    }
}