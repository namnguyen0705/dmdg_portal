using Microsoft.AspNet.Identity.EntityFramework;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models
{
    [Table("AppRoles")]
    public sealed class AppRole : IdentityRole
    {
        public AppRole() : base()
        {
        }

        public AppRole(string name, string description) : base(name)
        {
            this.Description = description;
        }

        public string Description { get; set; }
        public string GhiChu { set; get; }
        
        public bool? Status { set; get; }
    }
}