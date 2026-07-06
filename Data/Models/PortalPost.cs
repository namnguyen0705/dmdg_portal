using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Common.Enums;
using Data.Abstract;

namespace Data.Models
{
    [Table("PortalPosts")]
    public class PortalPost : Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }

        [Required]
        public string Name { set; get; }

        [Required]
        [Column(TypeName = "varchar")]
        public string Alias { set; get; }

        [Required]
        public int CategoryId { set; get; }

        public string Image { set; get; }

        public string Description { set; get; }

        public string Content { set; get; }

        public bool? HomeFlag { set; get; }
        public bool? HotFlag { set; get; }
        public int? ViewCount { set; get; }
        public string Tags { set; get; }
        public HienThiEnum? HienThi { set; get; }
        public bool? isViPham {get;set;}

        public DateTime? PublicDate { set; get; }
        [MaxLength(256)]
        public string PublicBy { set; get; }

        [ForeignKey("CategoryId")]
        public virtual PortalPostCategory PostCategory { set; get; }

        public virtual ICollection<PortalPostTag> PostTags { set; get; }
    }
}