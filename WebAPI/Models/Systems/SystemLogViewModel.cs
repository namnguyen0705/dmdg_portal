using System;
using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models.Systems
{
    public class SystemLogViewModel
    {
        public int Id { set; get; }
        public string Url { set; get; }
        public string CreatedDate { set; get; }
        public string IdAddress { set; get; }
        public int TotalRow { set; get; }
    }
}