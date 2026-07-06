using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models
{
    public class ThongBao
    {
        public ThongBao()
        {
            ThongBaoUsers = new List<ThongBaoUser>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }

        [StringLength(250)]
        [Required]
        public string Title { set; get; }

        public string Content { set; get; }
        public string Link { set; get; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { set; get; }
        public int Status { set; get; }
        public virtual ICollection<ThongBaoUser> ThongBaoUsers { get; set; }
    }
}
