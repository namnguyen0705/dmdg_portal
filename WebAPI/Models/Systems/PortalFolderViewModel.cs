using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models.Systems
{
    public class PortalFolderViewModel
    {
        public int Id { set; get; }
        [MaxLength(256)]
        public string Name { set; get; }
        [MaxLength(256)]
        public string Path { set; get; }
        public int? ParentId { set; get; }
    }
}