using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    [Table("PortalLibraryDetails")]
    public class PortalLibraryDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        public int IdLibrary { set; get; }
        public string Path { set; get; }
        public string Caption { set; get; }
        public string ThumbnailImage { set; get; }
        public int? DisplayOrder { set; get; }
        [ForeignKey("IdLibrary")]
        public virtual PortalLibrary PortalLibrary { set; get; }
    }
}
