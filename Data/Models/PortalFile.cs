using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Data.Abstract;

namespace Data.Models
{
    [Table("PortalFiles")]
    public class PortalFile: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        public int IdFolder { set; get; }
        [MaxLength(256)]
        public string Name { set; get; }
        [MaxLength(256)]
        public string Path { set; get; }
        [MaxLength(256)]
        public string NameThumb { set; get; }
        [MaxLength(256)]
        public string NameFullSize { set; get; }
        public bool IsImage { set; get; }
        [ForeignKey("IdFolder")]
        public virtual PortalFolder Folder { set; get; }
    }
}
