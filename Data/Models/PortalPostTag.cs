using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models
{
    [Table("PortalPostTags")]
    public class PortalPostTag
    {
        [Key]
        [Column(Order = 1)]
        public int PostId { set; get; }

        [Key]
        [Column(TypeName = "varchar",Order =2)]
        [MaxLength(50)]
        public string TagId { set; get; }

        [ForeignKey("PostId")]
        public virtual PortalPost Post { set; get; }

        [ForeignKey("TagId")]
        public virtual PortalTag Tag { set; get; }
    }
}