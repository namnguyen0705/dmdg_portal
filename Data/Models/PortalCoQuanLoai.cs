using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("PortalCoQuanLoai")]
    public class PortalCoQuanLoai
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID { get; set; }
        public int IDCoQuanBanHanh { get; set; }
        public int IDPortalDocumentCategory { get; set; }

        [ForeignKey("IDPortalDocumentCategory")]
        public virtual PortalDocumentCategory DocumentCategory { set; get; }
        [ForeignKey("IDCoQuanBanHanh")]
        public virtual PortalCoQuanBanHanh CoQuanBanHanh { set; get; }
    }
}
