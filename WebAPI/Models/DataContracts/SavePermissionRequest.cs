using System.Collections.Generic;
using WebAPI.Models.Systems;

namespace WebAPI.Models.DataContracts
{
    public class SavePermissionRequest
    {
        public string FunctionId { set; get; }
        public string IdRole { set; get; }

        public IList<PermissionViewModel> Permissions { get; set; }
    }
}