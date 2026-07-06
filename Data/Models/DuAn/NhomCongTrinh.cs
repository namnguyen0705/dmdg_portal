using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;
using Data.Abstract;

namespace Data.Models
{
    [Table("NhomCongTrinhs")]
    public class NhomCongTrinh : Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }

        public string Ten { get; set; }
    }
}
