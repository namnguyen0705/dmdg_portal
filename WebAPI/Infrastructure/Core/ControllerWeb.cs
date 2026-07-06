using System.Configuration;
using System.Web.Mvc;

namespace WebAPI.Infrastructure.Core
{
    public class ControllerWeb : Controller
    {
        public readonly string ConnectString = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        public readonly string ConnectStringWeb = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        public readonly string ConnectStringApp = ConfigurationManager.ConnectionStrings["DataConnectionApp"].ConnectionString;
    }
}