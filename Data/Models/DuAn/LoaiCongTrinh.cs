using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using Data.Abstract;

namespace Data.Models
{
    [Table("LoaiCongTrinhs")]
    public class LoaiCongTrinh : Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }

        public string Ten { get; set; }
        public ICollection<HangMucCongTrinh> HangMucCongTrinh { get; set; }
    }
}
