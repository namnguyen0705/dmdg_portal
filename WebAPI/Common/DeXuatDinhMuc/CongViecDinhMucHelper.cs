using Dapper;
using Data.Repositories.DeXuatDinhMuc;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using WebAPI.Models;

namespace WebAPI.Common.DeXuatDinhMuc
{
    public static class CongViecDinhMucHelper
    {
        static readonly string _connection = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;

        public static readonly string[] arrIgnore = new string[] { "CreatedDate", "CreatedBy", "UpdatedDate", "UpdatedBy", "Satus", "Delete", "DinhMuc", "IdDinhMuc", "ParentId", "Parent" };
        public static IEnumerable<int> GetListIdCongViec(int idLoaiDinhMuc, int idDinhMuc,IPortal_DinhMucRepository _dinhMucRepository)
        {
            var typeCongViec = _dinhMucRepository.GetTypeDinhMuc(idLoaiDinhMuc);
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                var result = conn.Query<Portal_CongViecDinhMucViewModel>($"select * from {typeCongViec.Name} where IdDinhMuc = {idDinhMuc} ORDER BY [Order] ASC",
                    CommandType.Text);
                conn.Close();
                return result.Select(x => x.Id);
            }
        }

        public static void UpdateCVDinhMuc(Portal_CongViecDinhMucViewModel congViec, int idLoai, List<PropertyInfo> lstproperties, Type typeCongViec, int id, List<PropertyInfo> lstprop)
        {
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                StringBuilder stringBuilder = new StringBuilder($"update {typeCongViec.Name} set ");
                int index = 0;
                var length = lstprop.Count;
                foreach (var prop in lstproperties)
                {
                    if (!lstprop.Any(x => x.Name == prop.Name)) continue;
                    var name = prop.Name;
                    var value = prop.GetValue(congViec, null);
                    var type = prop.PropertyType;
                    if (type == typeof(string))
                    {
                        stringBuilder.Append($"{name} = N'{value ?? string.Empty}'");
                    }
                    else
                    {
                        stringBuilder.Append($"{name} = {value ?? 0}");
                    }

                    if (index < length - 1) stringBuilder.Append(",");
                    index++;
                }
                stringBuilder.Append($" where Id = {id}");
                var comm = new SqlCommand(stringBuilder.Replace("Order", "[Order]").ToString(), conn);
                comm.ExecuteNonQuery();
                conn.Close();
            }
        }

        public static void AddCVDinhMuc(Portal_CongViecDinhMucViewModel congViec, int idLoai, List<PropertyInfo> lstproperties, Type typeCongViec, int id, List<PropertyInfo> lstprop, int idDinhMuc)
        {
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var length = lstprop.Count;
                int index = 0;
                StringBuilder stringBuilder = new StringBuilder($"insert into {typeCongViec.Name} ( ");

                foreach (var prop in lstproperties)
                {
                    if (!lstprop.Any(x => x.Name == prop.Name)) continue;
                    var name = prop.Name;
                    var value = prop.GetValue(congViec, null);
                    var type = prop.PropertyType;
                    stringBuilder.Append($"{name},");
                    index++;
                }
                stringBuilder.Append("IdDinhMuc) values (");
                index = 0;
                foreach (var prop in lstproperties)
                {
                    if (!lstprop.Any(x => x.Name == prop.Name)) continue;
                    var name = prop.Name;
                    var value = prop.GetValue(congViec, null);
                    var type = prop.PropertyType;
                    if (type == typeof(string))
                    {
                        stringBuilder.Append($"N'{value}'");
                    }
                    else
                    {
                        stringBuilder.Append($"{value ?? 0}");
                    }
                    stringBuilder.Append(",");
                    index++;
                }
                stringBuilder.Append($"{idDinhMuc})");
                var comm = new SqlCommand(stringBuilder.Replace("Order", "[Order]").ToString(), conn);
                comm.ExecuteNonQuery();
                conn.Close();
            }
        }

        public static IEnumerable<object> GetCongViec(int idLoaiDinhMuc, int idDinhMuc,IPortal_DinhMucRepository _dinhMucRepository)
        {
            var typeCongViec = _dinhMucRepository.GetTypeDinhMuc(idLoaiDinhMuc);
            using (var conn = new SqlConnection(_connection))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var result = conn.Query<object>($"select * from {typeCongViec.Name} where IdDinhMuc = {idDinhMuc} ORDER BY [Order] ASC",
                    CommandType.Text);
                conn.Close();
                return result;
            }
        }
    }
}