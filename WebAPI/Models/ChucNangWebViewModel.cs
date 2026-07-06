using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class ChucNangWebViewModel
    {
        public int Id { set; get; }
        public string Ma { set; get; }
        public string Ten { set; get; }
        public virtual ICollection<AppUserWebViewModel> AppUserWebs { set; get; }
    }
}