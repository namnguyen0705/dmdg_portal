using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models
{
    [Table("Functions")]
    public class Function
    {
        [Key]
        [StringLength(50)]
        [Column(TypeName = "varchar")]
        public string IdFunction { set; get; }

        [Required]
        [MaxLength(50)]
        public string Name { set; get; }

        [Required]
        [MaxLength(256)]
        public string Url { set; get; }

        public int DisplayOrder { set; get; }

        [StringLength(50)]
        [Column(TypeName = "varchar")]
        public string ParentId { set; get; }

        [ForeignKey("ParentId")]
        public virtual Function Parent { set; get; }


        public bool Status { set; get; }

        public bool Menu { set; get; }
        [MaxLength(20)]
        public string Color { set; get; }

        public string IconCss { get; set; }
        public virtual ICollection<Permission> Permissions { set; get; }
    }
}