using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class PortalReceiveEmailViewModel
    {
        public int Id { set; get; }
        public string Subject { set; get; }
        public string Body { set; get; }
        public string SentDate { set; get; }
        public bool Status { set; get; }
    }

    public class PortalReceiveEmailListViewModel
    {
        public int Id { set; get; }
        public string Subject { set; get; }
        public string Body { set; get; }
        public DateTime? SentDate { set; get; }
        public bool Status { set; get; }
    }
}