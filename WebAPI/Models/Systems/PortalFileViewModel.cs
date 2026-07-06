using System;
using System.ComponentModel.DataAnnotations;

namespace WebAPI.Models.Systems
{
    public class PortalFileViewModel
    {
        public int Id { set; get; }
        public int IdFolder { set; get; }
        [MaxLength(256)]
        public string Name { set; get; }
        [MaxLength(256)]
        public string Path { set; get; }
        [MaxLength(256)]
        public string NameThumb { set; get; }
        [MaxLength(256)]
        public string NameFullSize { set; get; }
        public bool IsImage { set; get; }
        public DateTime CreatedDate { get; set; }
        public string CreatedBy { get; set; }
    }
}