using AutoMapper;
using Data.Infrastructure;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Common;
using WebAPI.Infrastructure.Core;
using WebAPI.Infrastructure.Extensions;
using WebAPI.Models;
using WebAPI.Providers;
using System.Threading.Tasks;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using Dapper;
using System.Web;
using System.IO;
using System.Globalization;

namespace WebAPI.Controllers.Api
{
    public class SystemHistorysAPIController
    {
        readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnectionDM"].ConnectionString;
        public void Create(SystemHistorysViewModel vm)
        {
            try
            {
                using (var conn = new SqlConnection(_connection))
                {
                    if (conn.State == ConnectionState.Closed)
                    {
                        conn.Open();
                    }

                    string data = vm.ChucNang + '|' + vm.HanhDong + '|' + vm.NoiDung + '|' + DateTime.Now.ToString("MM/dd/yyyy hh:mm:ss") + '|' + vm.NguoiThucHien;
                    var paramaters = new DynamicParameters();
                    paramaters.Add("@data", data);
                    int re = conn.ExecuteAsync("HeThong_GhiNhatKy", paramaters, null, 1800, CommandType.StoredProcedure).Result;
                    
                    conn.Close();
                }
            }
            catch (Exception e)
            {
               
            }
        }
    }
}
