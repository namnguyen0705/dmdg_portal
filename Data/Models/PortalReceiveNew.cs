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
    [Table("PortalReceiveNews")]
    public class PortalReceiveNew: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        [MaxLength(128)]
        public string FullName { set; get; }
        [MaxLength(128)]
        public string Email { set; get; }
    }
}
