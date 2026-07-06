using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Common.Enums;
using Data.Abstract;

namespace Data.Models
{
    [Table("PortalGTTNhoms")]
    public class PortalGTTNhom : Auditable
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { set; get; }

        public int? IDGTT { set; get; }

        public int? IDGTTTiepNhan { set; get; }

        public int? CategoryId { set; get; }

        [ForeignKey("IDGTT")]
        public virtual PortalGTT PortalGTT { set; get; }

        [ForeignKey("IDGTTTiepNhan")]
        public virtual PortalGTTTiepNhan PortalGTTTiepNhan { set; get; }

        [ForeignKey("CategoryId")]
        public virtual PortalGTTCategory PostCategory { set; get; }

    }
}