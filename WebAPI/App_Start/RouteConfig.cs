using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace WebAPI
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            // BotDetect requests must not be routed
            routes.IgnoreRoute("{*botdetect}",
              new { botdetect = @"(.*)BotDetectCaptcha\.ashx" });
            #region DeXuat
            routes.MapRoute(
               name: "don-gia",
               url: "de-xuat/don-gia.html",
               defaults: new { controller = "DeXuat", action = "DeXuatDonGia" }
           );
            routes.MapRoute(
               name: "chi-so-gia",
               url: "de-xuat/chi-so-gia.html",
               defaults: new { controller = "DeXuat", action = "DeXuatChiSoGia" }
           );
            routes.MapRoute(
               name: "gia-may-thi-cong",
               url: "de-xuat/gia-may-thi-cong.html",
               defaults: new { controller = "DeXuat", action = "DeXuatMayThiCong" }
           );
            routes.MapRoute(
               name: "gia-nhan-cong",
               url: "de-xuat/gia-nhan-cong.html",
               defaults: new { controller = "DeXuat", action = "DeXuatNhanCong" }
           );
            routes.MapRoute(
               name: "gia-vat-lieu",
               url: "de-xuat/gia-vat-lieu.html",
               defaults: new { controller = "DeXuat", action = "DeXuatVatLieu" }
           );
            routes.MapRoute(
               name: "quan-ly-hop-dong",
               url: "de-xuat/quan-ly-hop-dong.html",
               defaults: new { controller = "DeXuat", action = "DeXuatQuanLyHopDong" }
           );
            routes.MapRoute(
               name: "suat-von-dau-tu",
               url: "de-xuat/suat-von-dau-tu.html",
               defaults: new { controller = "DeXuat", action = "DeXuatSuatVon" }
           );
            routes.MapRoute(
               name: "uploadfiles",
               url: "de-xuat/UploadFiles",
               defaults: new { controller = "DeXuat", action = "UploadFiles" }
           );
            #endregion
            routes.MapRoute(
                name: "index",
                url: "index.html",
                defaults: new { controller = "Home", action = "Index" },
                namespaces: new[] { "Web.Controllers" }
            );
            //enable attribute routing
            routes.MapMvcAttributeRoutes();
            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
          
        }
    }
}
