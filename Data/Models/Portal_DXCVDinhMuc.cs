using Data.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Data.Models
{
    public class Portal_DXCVDinhMuc
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Ma { get; set; }
        public string Ten { get; set; }
        public string DonVi { get; set; }
        public int IDChuongMuc { get; set; }
        [ForeignKey("IDChuongMuc")]
        public virtual Portal_DXCMDinhMuc Portal_DXCMDinhMuc { set; get; }
    }
}
