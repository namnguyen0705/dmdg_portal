using System;
using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models
{
    public class PortalReceiveNewViewModel
    {
        public int Id { set; get; }
        [MaxLength(128)]
        public string FullName { set; get; }
        [MaxLength(128)]
        [Required(ErrorMessage = "The email address is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { set; get; }
        public DateTime CreatedDate { set; get; }
        public bool Status { set; get; }
    }
}