using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using Common.Enums;

namespace WebAPI.Models
{
    public class PortalGTTVCongViewModel
    {
        public int Id { set; get; }

        public string Name { set; get; }

        public string Alias { set; get; }

        public int Order { set; get; }
        public string FilePath { set; get; }
        
        public string Image { set; get; }

        public string Description { set; get; }

        public string Content { set; get; }
        public string SoHieu { set; get; }
        public string DonViBaoGia { set; get; }
        public string NgayBanHanh { set; get; }
        public DateTime? ThoiDiemBaoGia { set; get; }
        public DateTime? ThoiHanBaoGia { set; get; }
        public int? IdCoQuanBanHanh { set; get; }

        public List<int?> Nhoms { get; set; }
    }
}