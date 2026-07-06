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
    [Table("PortalDocumentCategories")]
    public class PortalDocumentCategory: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        public string Name { set; get; }
        [Column(TypeName = "varchar")]
        [MaxLength(256)]
        public string Alias { set; get; }
        public string Description { set; get; }
        public int? DisplayOrder { set; get; }
        public string Note { set; get; }
    }
}
