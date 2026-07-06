using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class AppUserWeb
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        [MaxLength(128)]
        public string IdUser { set; get; }
        public int IdChucNangWeb { set; get; }
        [ForeignKey("IdUser")]
        public virtual AppUser AppUser { set; get; }
        [ForeignKey("IdChucNangWeb")]
        public virtual ChucNangWeb ChucNangWeb { set; get; }
    }
}
