using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models
{
    [Table("PortalContactDetails")]
    public class PortalContactDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }
        [MaxLength(256)]
        public string Logo { set; get; }

        [StringLength(250)]
        [Required]
        public string Name { set; get; }
        [MaxLength(500)]
        public string Description { set; get; }

        [StringLength(50)]
        public string Phone { set; get; }

        [StringLength(250)]
        public string Email { set; get; }

        [StringLength(250)]
        public string Website { set; get; }

        [StringLength(250)]
        public string Address { set; get; }
        [MaxLength(256)]
        public string Facebook { set; get; }
        [MaxLength(256)]
        public string Youtube { set; get; }
        [MaxLength(256)]
        public string YoutubeDetail { set; get; }
        [MaxLength(256)]
        public string Google { set; get; }
        [MaxLength(256)]
        public string Twitter { set; get; }
        [MaxLength(256)]
        public string Linkedin { set; get; }
        [MaxLength(128)]
        public string Fax { set; get; }
        public string Other { set; get; }

        public double? Lat { set; get; }

        public double? Lng { set; get; }
        [MaxLength(256)]
        public string Office { set; get; }
        public string TenTiengAnh { set; get; }
        public string facebookImg { get; set; }
        public string twitterImg { get; set; }
        public string googleImg { get; set; }
        public string instagramImg { get; set; }
        public string youtubeImg { get; set; }
        public string Favicon { get; set; }
        public string DieuKhoanDangKy { get; set; }
        public string FileMauDangKyUrl { get; set; }
        public string TenFileMau { get; set; }  
        public string FileMauDangKyCaNhanUrl { get; set; }
        public string TenFileMauCaNhan { get; set; }
        public string FileMauThayDoiUrl { get; set; }
        public string TenFileMauThayDoi { get; set; }
    }
}
