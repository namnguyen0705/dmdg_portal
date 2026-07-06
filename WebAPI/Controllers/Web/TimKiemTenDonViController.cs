using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebAPI.Infrastructure.Core;
using Data.Repositories;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using Dapper;
using WebAPI.Models;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using Newtonsoft.Json;

namespace WebAPI.Controllers.Web
{
    public class TimKiemTenDonViController : Controller
    {
        private readonly IDanhMucTinhRepository _danhMucTinhRepository;
        public readonly string ConnectStringApp = ConfigurationManager.ConnectionStrings["DataConnectionApp"].ConnectionString;
        public readonly string ConnectStringNew = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;

        public TimKiemTenDonViController(IDanhMucTinhRepository danhMucTinhRepository)
        {
            _danhMucTinhRepository = danhMucTinhRepository;
        }

        //public static List<dynamic>prevValue = new List<dynamic>();
        //public static string prevValue;

        //[HttpPost]
        //public async Task<ActionResult> DonViTKDonGia(string prefix)
        //{
        //    if(prefix.Length == 0)
        //    {
        //        prevValue = null;
        //    }

        //        IEnumerable<ListCoQuan> donvis = new List<ListCoQuan>();
        //        if (prefix.Length == 1)
        //        {
        //        using (var conn = new SqlConnection(ConnectStringNew))
        //        {
        //            if (conn.State == ConnectionState.Closed)
        //            {
        //                await conn.OpenAsync();
        //            }
        //            prevValue = null;
        //            donvis = await conn.QueryAsync<ListCoQuan>("dx_DonGia_GetAllTenCoQuanBanHanh", null, null, null, CommandType.StoredProcedure);
        //            var Name = (from N in donvis
        //                        where N.TenCoQuanBanHanh.ToLower().Contains(prefix.ToLower())
        //                        select new { Name = N.TenCoQuanBanHanh });
        //            prevValue = JsonConvert.SerializeObject(Name);
        //            return Json(Name, JsonRequestBehavior.AllowGet);
        //        }
        //        }
        //        if (prefix.Length > 1)
        //        {
        //            if (prevValue == null)
        //            {
        //                using (var conn1 = new SqlConnection(ConnectStringNew))
        //                {
        //                    if (conn1.State == ConnectionState.Closed)
        //                    {
        //                        await conn1.OpenAsync();
        //                    }
        //                    var donvis1 = await conn1.QueryAsync<ListCoQuan>("dx_DonGia_GetAllTenCoQuanBanHanh", null, null, null, CommandType.StoredProcedure);
        //                    var Name1 = (from N in donvis1
        //                                 where N.TenCoQuanBanHanh.ToLower().Contains(prefix.ToLower())
        //                                 select new { Name = N.TenCoQuanBanHanh });
        //                prevValue = null;
        //                prevValue = JsonConvert.SerializeObject(Name1).ToString();
        //                return Json(Name1, JsonRequestBehavior.AllowGet);
        //            }
        //        }
        //            else
        //            {
        //            var s = new JavaScriptSerializer().Deserialize<List<ListName>>(prevValue);
        //            var NextName = (from N in s
        //                            where N.Name.ToLower().Contains(prefix.ToLower())
        //                            select new { Name = N.Name });
        //            prevValue = null;
        //            if(prevValue != "[]")
        //            {
        //                prevValue = JsonConvert.SerializeObject(NextName).ToString();
        //            }
        //            return Json(NextName, JsonRequestBehavior.AllowGet);
        //        }
        //        }
        //    return Json(prevValue, JsonRequestBehavior.AllowGet);
        //}

        [HttpPost]
        public async Task<ActionResult> DonViTKDonGia(string prefix)
        {
            using (var conn = new SqlConnection(ConnectStringNew))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    await conn.OpenAsync();
                }
                //var donvis = await conn.QueryAsync<ListCoQuan>("dx_DonGia_GetAllTenCoQuanBanHanh", null, null, null, CommandType.StoredProcedure);
                string items = (string)System.Web.HttpContext.Current.Session["lstItem"];
                var lst = new JavaScriptSerializer().Deserialize<List<ListCoQuan>>(items);

                var Name = (from N in lst
                            where N.TenCoQuanBanHanh.ToLower().Contains(prefix.ToLower())
                            select new { Name = N.TenCoQuanBanHanh });
                return Json(Name, JsonRequestBehavior.AllowGet);
            }
        }
    }

    public class ListCoQuan
    {
        public string TenCoQuanBanHanh { get; set; }
    }

    public class ListName
    {
        public string Name { get; set; }
    }
}