using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.Models
{
    public class SystemHistorysViewModel
    {
		public string ChucNang { get; set; }
		public int HanhDong { get; set; }
		public string NoiDung { get; set; }
		public DateTime NgayThucHien { get; set; }
		public string NguoiThucHien { get; set; }
	}
}