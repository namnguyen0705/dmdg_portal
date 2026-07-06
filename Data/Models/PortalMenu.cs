using Data.Abstract;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common.Enums;

namespace Data.Models
{
    public class PortalMenu: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }

        [Required]
        [MaxLength(256)]
        public string Name { set; get; }

        [MaxLength(500)]
        public string Description { set; get; }
        [MaxLength(500)]
        public string Controller { set; get; }
        [MaxLength(500)]
        public string Action { set; get; }

        public int? ParentId { set; get; }
        public int? DisplayOrder { set; get; }

        [MaxLength(256)]
        public string Url { set; get; }
        [MaxLength(256)]
        public string IconCss { set; get; }
        public bool IsMenuChinh { set; get; }
        public bool IsMenuTraCuu { set; get; }

        [ForeignKey("ParentId")]
        public virtual PortalMenu Parent { set; get; }
        public virtual ICollection<PortalMenu> Childrens { set; get; }
    }
}
