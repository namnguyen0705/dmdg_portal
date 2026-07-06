

using System;
using System.Web;
using System.Web.Mvc;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using WebAPI.Infrastructure.Core;

namespace WebAPI.Providers
{
    public class AuditAttribute : ActionFilterAttribute
    {
        //public override void OnActionExecuted(HttpActionExecutedContext filterContext)
        //{

        //    SystemLog systemLog = new SystemLog()
        //    {

        //        IdAddress = ((HttpContextWrapper)filterContext.Request.Properties["MS_HttpContext"]).Request.UserHostAddress,

        //        //Url = request.ActionDescriptor.ControllerDescriptor.ControllerName +"/" + request.ActionDescriptor.ActionName,
        //        Url = filterContext.Request.RequestUri.ToString(),

        //        CreatedDate = DateTime.Now
        //    };

        //    ServiceFactory.Get<SystemLogService>().Add(systemLog);
        //    ServiceFactory.Get<SystemLogService>().Save();

        //    base.OnActionExecuted(filterContext);

        //}
        //protected DateTime start_time;

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            //start_time = DateTime.Now;
            if (filterContext.HttpContext.Request.Url != null)
            {
                SystemLog systemLog = new SystemLog()
                {

                    IdAddress = filterContext.HttpContext.Request.UserHostAddress,

                    //Url = request.ActionDescriptor.ControllerDescriptor.ControllerName +"/" + request.ActionDescriptor.ActionName,
                    Url = filterContext.HttpContext.Request.Url.ToString(),

                    CreatedDate = DateTime.Now
                };

                ServiceFactory.Get<ISystemLogRepository>().Add(systemLog);
                ServiceFactory.Get<IUnitOfWork>().Commit();
            }

            

            //base.OnActionExecuted(filterContext);

        }

        public override void OnResultExecuted(ResultExecutedContext filterContext)
        {
            //RouteData route_data = filterContext.RouteData;
            //TimeSpan duration = (DateTime.Now - start_time);
            //string controller = (string)route_data.Values["controller"];
            //string action = (string)route_data.Values["action"];
            //DateTime created_at = DateTime.Now;
            ////Save all your required values, including user id and whatnot here.
            ////The duration variable will allow you to see expensive page loads on the controller, this can be useful when clients complain about something being slow.
        }
    }
}