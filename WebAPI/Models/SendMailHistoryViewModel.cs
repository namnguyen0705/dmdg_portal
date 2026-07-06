using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class SendMailHistoryViewModel
    {
        public int Id { get; set; }
        public int IdMail { get; set; }
        public string UserName { get; set; }
        public DateTime SentDate { get; set; }
    }
}