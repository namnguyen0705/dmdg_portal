using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Data.Models
{
    public class ThongBaoUser
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        public string UserId { get; set; }

        public bool HasRead { get; set; }

        public int ThongBaoId { get; set; }
        [ForeignKey("ThongBaoId")]
        public virtual ThongBao ThongBao { get; set; }
    }
}
