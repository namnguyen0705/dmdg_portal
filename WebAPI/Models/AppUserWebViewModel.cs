using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.Models.Systems;

namespace WebAPI.Models
{
    public class AppUserWebViewModel
    {
        public int Id { set; get; }
        public string IdUser { set; get; }
        public int IdChucNangWeb { set; get; }
        public virtual AppUserViewModel AppUser { set; get; }
        public virtual ChucNangWebViewModel ChucNangWeb { set; get; }
    }
}