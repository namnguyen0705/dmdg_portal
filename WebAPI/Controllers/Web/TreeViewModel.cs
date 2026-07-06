using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Controllers.Web
{
    public class TreeViewModel
    {
        //public TreeViewModel()
        //{
        //    children = new List<TreeViewModel>();
        //}
        public int id { set; get; }
        public int? ParentId { set; get; }
        public string text { set; get; }
        public List<TreeViewModel> children { set; get; }
    }
}