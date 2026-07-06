using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Data.Abstract;

namespace Data.Models
{
    [Table("PortalLibraries")]
    public class PortalLibrary: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        [MaxLength(128)]
        public string Name { set; get; }
        [Required]
        [MaxLength(256)]
        [Column(TypeName = "varchar")]
        public string Alias { set; get; }
        public int Type { set; get; }
        [MaxLength(256)]
        public string Url { set; get; }
        [MaxLength(256)]
        public string ThumbnailImage { set; get; }
        public string Description { set; get; }
        public bool HomeFlag { set; get; }
        public virtual ICollection<PortalLibraryDetail> PortalLibraryDetails { set; get; }
    }
}
