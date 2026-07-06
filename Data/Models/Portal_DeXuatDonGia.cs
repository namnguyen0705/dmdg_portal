using Data.Abstract.DeXuat;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class Portal_DeXuatDonGia: DeXuatBaseModel
    {
        public virtual ICollection<Portal_CongViecDonGia> CongViecDonGias { get; set; }
    }
}
