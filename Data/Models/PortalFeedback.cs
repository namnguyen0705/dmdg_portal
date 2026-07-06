using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models
{
    [Table("PortalFeedbacks")]
    public class PortalFeedback
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }

        [StringLength(250)]
        [Required]
        public string Name { set; get; }

        [StringLength(250)]
        public string Email { set; get; }
        [StringLength(128)]
        public string Phone { set; get; }
        public string Subject { set; get; }
        public int? MucDongGop { set; get; }
        public string Message { set; get; }

        public DateTime CreatedDate { set; get; }
        public string FilePath { set; get; }

        public bool Status { set; get; }
        public bool isView { get; set; }

        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Content { get; set; }
        public DateTime? ReplyDate { set; get; }
    }
}
