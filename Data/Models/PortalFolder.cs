using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Data.Abstract;

namespace Data.Models
{
    [Table("PortalFolders")]
    public class PortalFolder: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        [MaxLength(256)]
        public string Name { set; get; }
        [MaxLength(256)]
        public string Path { set; get; }
        public int? ParentId { set; get; }
        [ForeignKey("ParentId")]
        public virtual PortalFolder ParentFolder { set; get; }
    }
}
