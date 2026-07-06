using Data.Abstract.DeXuat;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class Portal_DeXuatSuatVonDauTu:DeXuatBaseModel
    {
        public virtual ICollection<Portal_CongViecSuatVonDauTu> CongViecSuatVons { get; set; }
    }
}
