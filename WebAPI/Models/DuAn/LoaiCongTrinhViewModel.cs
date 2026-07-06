
using Data.Models;
using System.Collections.Generic;

namespace WebAPI.Models
{
    public class LoaiCongTrinhViewModel
    {
        public int Id { set; get; }
        public string Ten { get; set; }
        public ICollection<HangMucCongTrinh> HangMucCongTrinh { get; set; }
    }
}
