using System;
using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models.Systems
{
    public class ApplicationRoleViewModel
    {
        public string Id { set; get; }

        [Required(ErrorMessage = "Bạn phải nhập tên")]
        public string Name { set; get; }

        public string Description { set; get; }
        public string GhiChu { set; get; }
        public bool? Status { set; get; }


    }
}