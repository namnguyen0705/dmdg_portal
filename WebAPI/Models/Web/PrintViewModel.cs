using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models.Web
{
    public class PrintViewModel
    {
        public PortalPostViewModel PostViewModel { set; get; }
        public PortalContactDetailViewModel ContactDetailViewModel { set; get; }
    }
}