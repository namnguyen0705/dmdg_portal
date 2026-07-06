using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models.Systems
{
    public class FunctionViewModel
    {
        public string IdFunction { set; get; }

        [Required]
        [MaxLength(50)]
        public string Name { set; get; }

        [Required]
        [MaxLength(256)]
        public string Url { set; get; }

        public int DisplayOrder { set; get; }

        public string ParentId { set; get; }

        public FunctionViewModel Parent { set; get; }
        public bool Menu { set; get; }
        [MaxLength(20)]
        public string Color { set; get; }

        public ICollection<FunctionViewModel> ChildFunctions { set; get; }
        public ICollection<PermissionViewModel> Permissions { set; get; }


        public bool Status { set; get; }

        public string IconCss { get; set; }
        public bool? Them { set; get; }
        public bool? Sua { set; get; }
        public bool? Xoa { set; get; }
        public bool? Xem { set; get; }
    }
}