using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;
using Common.Enums;

namespace WebAPI.Models
{
    public class PortalGTTNhomViewModel
    {
        public int Id { set; get; }
        public int IDGTT { set; get; }
        public int CategoryId { set; get; }
        public virtual PortalGTTCategoryViewModel PostCategory { set; get; }
    }
}