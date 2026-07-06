using System.Collections.Generic;
using System.Linq;
using WebAPI.Models;

namespace WebAPI.Infrastructure.Core
{
    public class PaginationSet<T>
    {
        public int PageIndex { set; get; }
        public int PageSize { get; set; }
        public int TotalRows { set; get; }
        public IEnumerable<T> Items { set; get; }
        public IEnumerable<T> FilterItems { get; set; }
        //web
        public int Cout
        {
            get
            {
                return (Items != null) ? Items.Count() : 0;
            }
        }
        public int Page { set; get; }
        public int TotalPages { set; get; }
        public int TotalCount { set; get; }
        public int MaxPages { set; get; }

        //footer trang quản trị
        public string BGFooter {get;set;}
        //header trang quản trị
        public string Slide { get; set; }
    }
}