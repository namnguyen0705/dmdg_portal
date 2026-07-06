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
    [Table("PortalReceiveEmails")]
    public class PortalReceiveEmail : Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        [MaxLength(1000)]
        public string Subject { set; get; }
        public string Body { set; get; }
        public DateTime? SentDate { set; get; }

    }
}
