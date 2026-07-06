using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Models
{
    public class Portal_FileDeXuat
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [MaxLength(500)]
        public string DuongDanFile { get; set; }
        [Required]
        [MaxLength(500)]
        public string TenFile { get; set; }
        public bool IsExcel { get; set; }
        public bool DaImport { get; set; }
    }
}
