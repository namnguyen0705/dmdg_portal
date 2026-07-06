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
    public class Portal_DXCMDinhMuc : Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Ma { get; set; }
        public string Ten { get; set; }
        public string NoiDung { get; set; }
        public string GhiChu { get; set; }

        public int? IdDinhMuc { get; set; }
        [ForeignKey("IdDinhMuc")]
        public virtual Portal_DXDinhMuc Portal_DXDinhMuc { set; get; }

        public int? ParentId { get; set; }
        [ForeignKey("ParentId")]
        public virtual Portal_DXCMDinhMuc Portal_DXCMDinhMucCha { set; get; }
    }
}
