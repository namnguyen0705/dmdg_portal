using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Data.Abstract;

namespace Data.Models
{
    [Table("PortalComments")]
    public class PortalComment: Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public  int Id { set; get; }
        public int? IdPost { set; get; }
        public int? IdLibrary { set; get; }
        [MaxLength(128)]
        [Required(ErrorMessage = "Bạn cần nhập họ và tên.")]
        public string FullName { set; get; }
        [Required(ErrorMessage = "Bạn cần nhập nội dung bình luận.")]
        public string Content { set; get; }
        [MaxLength(128)]
        [EmailAddress(ErrorMessage = "Sai định dạng email")]
        [Required(ErrorMessage = "Bạn cần nhập địa chỉ email.")]
        public string Email { set; get; }
        [ForeignKey("IdPost")]
        public virtual PortalPost Post { set; get; }
        public bool? isViPham { get; set; }
    }
}
