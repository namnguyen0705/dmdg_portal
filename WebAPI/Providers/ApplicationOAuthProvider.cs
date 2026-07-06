using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using Common;
using Dapper;
using Data.Models;
using Data.Repositories;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RestSharp;
using RestSharp.Authenticators;
using WebAPI.Infrastructure.Core;
using WebAPI.Models;
using WebAPI.Models.Systems;

namespace WebAPI.Providers
{
    public class ApplicationOAuthProvider : OAuthAuthorizationServerProvider
    {
        private readonly string _publicClientId;
        readonly string connectionApp = ConfigurationManager.ConnectionStrings["DataConnectionApp"].ConnectionString;
        string connectionNew = ConfigurationManager.ConnectionStrings["DataConnection"].ConnectionString;
        public ApplicationOAuthProvider(string publicClientId)
        {
            if (publicClientId == null)
            {
                throw new ArgumentNullException("publicClientId");
            }

            _publicClientId = publicClientId;
        }

        public override async Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            context.Validated();
            await Task.FromResult<object>(null);
        }

        //public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        //{

        //    UserManager<AppUser> userManager = context.OwinContext.GetUserManager<UserManager<AppUser>>();
        //    AppUser user = null;
        //    var client = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/oauth/token");
        //    var request = new RestRequest(Method.POST);
        //    request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
        //    request.AddParameter("userName", context.UserName);
        //    request.AddParameter("password", context.Password);
        //    request.AddParameter("grant_type", "password");
        //    request.AddParameter("CODE", "PORTAL");
        //    IRestResponse response = client.Execute(request);
        //    if (response.StatusCode == HttpStatusCode.OK)
        //    {
        //        user = await userManager.FindByNameAsync(context.UserName);
        //    }
        //    else
        //    {
        //        context.SetError("invalid_grant", response.ErrorMessage);
        //    }
        //    //try
        //    //{
        //    //    user = await userManager.FindAsync(context.UserName, context.Password);
        //    //}
        //    //catch
        //    //{
        //    //    // Could not retrieve the user due to error.
        //    //    context.SetError("server_error", "Lỗi trong quá trình xử lý.");
        //    //    context.Rejected();
        //    //    return;
        //    //}
        //    if (user != null && user.Status && user.IsSystem)
        //    {
        //        var roles = userManager.GetRoles(user.Id);
        //        if (roles.Count > 0)
        //        {
        //            context.Options.AccessTokenExpireTimeSpan = TimeSpan.FromDays(14);
        //            var permissions = ServiceFactory.Get<IPermissionRepository>().GetByUserId(user.Id);
        //            var permissionViewModels = AutoMapper.Mapper.Map<ICollection<Permission>, ICollection<PermissionViewModel>>(permissions);

        //            ClaimsIdentity identity = await userManager.CreateIdentityAsync(user, DefaultAuthenticationTypes.ExternalBearer);
        //            string avatar = string.IsNullOrEmpty(user.Avatar) ? "" : user.Avatar;
        //            string email = string.IsNullOrEmpty(user.Email) ? "" : user.Email;
        //            identity.AddClaim(new Claim("fullName", user.FullName));
        //            identity.AddClaim(new Claim("avatar", avatar));
        //            identity.AddClaim(new Claim("email", email));
        //            identity.AddClaim(new Claim("username", user.UserName));
        //            identity.AddClaim(new Claim("roles", JsonConvert.SerializeObject(roles)));
        //            identity.AddClaim(new Claim("permissions", JsonConvert.SerializeObject(permissionViewModels)));
        //            var props = new AuthenticationProperties(new Dictionary<string, string>
        //            {
        //                {"fullName", user.FullName},
        //                {"avatar", avatar },
        //                {"email", email},
        //                {"username", user.UserName},
        //                {"permissions",JsonConvert.SerializeObject(permissionViewModels) },
        //                {"roles",JsonConvert.SerializeObject(roles) }

        //            });
        //            context.Validated(new AuthenticationTicket(identity, props));
        //            return;
        //        }
        //        else
        //        {
        //            context.SetError("invalid_grant", "Tài khoản không được phân quyền!");
        //            var authenticationManager = HttpContext.Current.GetOwinContext().Authentication;
        //            authenticationManager.SignOut();
        //            return;
        //        }

        //    }
        //    else
        //    {
        //        context.SetError("invalid_grant", "Tài khoản hoặc mật khẩu không đúng.");
        //        return;
        //        //context.Rejected();
        //    }
        //}

        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            using (var conn = new SqlConnection(connectionApp))
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }
                var parameters = new DynamicParameters();
                parameters.Add("@UserName", context.UserName);
                var result = await conn.QueryFirstOrDefaultAsync<AppUserAsync>("Account_GetByUserName", parameters, null, null, CommandType.StoredProcedure);
                DateTime today = DateTime.Now;

                UserManager<AppUser> userManager = context.OwinContext.GetUserManager<UserManager<AppUser>>();
                userManager.MaxFailedAccessAttemptsBeforeLockout = 5;
                userManager.UserLockoutEnabledByDefault = true;
                userManager.DefaultAccountLockoutTimeSpan = TimeSpan.FromMinutes(5);

                AppUser user = null;
                var client = new RestClient(ConfigHelper.GetByKey("APIAPP") + "/api/oauth/token");
                var request = new RestRequest(Method.POST);
                request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
                request.AddParameter("userName", context.UserName);
                request.AddParameter("password", context.Password);
                request.AddParameter("grant_type", "password");
                request.AddParameter("CODE", "PORTAL");
                IRestResponse response = client.Execute(request);
                var lockOutUser = userManager.FindByName(context.UserName);
                string tokenApp = "";
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    user = await userManager.FindByNameAsync(context.UserName);
                    dynamic data = JObject.Parse(response.Content);
                    tokenApp = data.access_token;
                    
                }
                else
                {
                    context.SetError("invalid_grant", response.ErrorMessage);
                }
                //try
                //{
                //    user = await userManager.FindAsync(context.UserName, context.Password);
                //}
                //catch
                //{
                //    // Could not retrieve the user due to error.
                //    context.SetError("server_error", "Lỗi trong quá trình xử lý.");
                //    context.Rejected();
                //    return;
                //}
                if(lockOutUser != null)
                {
                    if (user != null && user.Status && user.IsSystem && lockOutUser.isBlocked != true)
                    {
                        if ((user.Status && result.NgayHetHan > today) || user.UserName == "Admin")
                        {
                            var roles = userManager.GetRoles(user.Id);
                            if (roles.Count > 0)
                            {
                                context.Options.AccessTokenExpireTimeSpan = TimeSpan.FromDays(14);
                                var permissions = ServiceFactory.Get<IPermissionRepository>().GetByUserId(user.Id);
                                var permissionViewModels = AutoMapper.Mapper.Map<ICollection<Permission>, ICollection<PermissionViewModel>>(permissions);

                                ClaimsIdentity identity = await userManager.CreateIdentityAsync(user, DefaultAuthenticationTypes.ExternalBearer);
                                string avatar = string.IsNullOrEmpty(user.Avatar) ? "" : user.Avatar;
                                string email = string.IsNullOrEmpty(user.Email) ? "" : user.Email;
                                identity.AddClaim(new Claim("fullName", user.FullName));
                                identity.AddClaim(new Claim("avatar", avatar));
                                identity.AddClaim(new Claim("email", email));
                                identity.AddClaim(new Claim("tokenapp", tokenApp));
                                identity.AddClaim(new Claim("username", user.UserName));
                                identity.AddClaim(new Claim("roles", JsonConvert.SerializeObject(roles)));
                                identity.AddClaim(new Claim("permissions", JsonConvert.SerializeObject(permissionViewModels)));
                                var props = new AuthenticationProperties(new Dictionary<string, string>
                                {
                                    {"fullName", user.FullName},
                                    {"id", user.Id},
                                    {"avatar", avatar },
                                    {"email", email},
                                    {"tokenapp", tokenApp},
                                    {"username", user.UserName},
                                    {"permissions",JsonConvert.SerializeObject(permissionViewModels) },
                                    {"roles",JsonConvert.SerializeObject(roles) }
                                });
                                context.Validated(new AuthenticationTicket(identity, props));

                                user.AccessFailedCount = 0;
                                userManager.Update(user);
                                //Code cập nhật sang db app
                                //Khi đăng nhập vào sẽ reset lại số lần đăng nhập fail trước đó
                                using (var connNew = new SqlConnection(connectionApp))
                                {
                                    if (connNew.State == ConnectionState.Closed)
                                    {
                                        connNew.Open();
                                    }
                                    var paramNew = new DynamicParameters();
                                    paramNew.Add("@UserName", user.UserName);
                                    paramNew.Add("@AccessFailedCount", 0);
                                    connNew.Execute("Account_Update_AccessFailedCount", paramNew, null, null, CommandType.StoredProcedure);
                                }

                                return;
                            }
                            else
                            {
                                context.SetError("invalid_grant", "Tài khoản không được phân quyền!");
                                var authenticationManager = HttpContext.Current.GetOwinContext().Authentication;
                                authenticationManager.SignOut();
                                return;
                            }

                        }
                        else
                        {
                            context.SetError("invalid_grant", "Tài khoản đã hết hạn");
                        }
                    }
                    else
                    {
                        string msg;
                        if (lockOutUser?.isBlocked == true)
                        {
                            msg = "Tài khoản đã bị khóa do đăng nhập sai 5 lần liên tiếp. Vui lòng dùng chính địa chỉ email đăng ký tài khoản để liên hệ đến email csdl.cuckinhtexaydung@moc.gov.vn. Quản trị viên sẽ xác minh thông tin và hỗ trợ.";
                        }
                        else
                        {
                            if (lockOutUser?.AccessFailedCount == 4)
                            {
                                lockOutUser.LockoutEnabled = true;
                                lockOutUser.isBlocked = true;
                                msg = "Tài khoản đã bị khóa do đăng nhập sai " + userManager.MaxFailedAccessAttemptsBeforeLockout + " lần liên tiếp. Vui lòng dùng chính địa chỉ email đăng ký tài khoản để liên hệ đến email csdl.cuckinhtexaydung@moc.gov.vn. Quản trị viên sẽ xác minh thông tin và hỗ trợ.";
                            }
                            else
                            {
                                msg = "Tài khoản hoặc mật khẩu không đúng.";
                            }
                            if (lockOutUser.UserName != "Admin")
                            {
                                await userManager.AccessFailedAsync(lockOutUser?.Id);
                            }
                        }

                        //Code cập nhật sang db app
                        using(var connNew = new SqlConnection(connectionApp))
                        {
                            if(connNew.State == ConnectionState.Closed)
                            {
                                connNew.Open();
                            }
                            var paramNew = new DynamicParameters();
                            paramNew.Add("@UserName", lockOutUser.UserName);
                            paramNew.Add("@AccessFailedCount", lockOutUser.AccessFailedCount);
                            paramNew.Add("@IsBlocked", lockOutUser.isBlocked);

                            connNew.Execute("Account_Update_TrangThaiUser", paramNew, null, null, CommandType.StoredProcedure);
                        }

                        context.SetError("invalid_grant", msg);
                        //context.Rejected();
                        return;
                    }
                }
                else
                {
                    context.SetError("invalid_grant", "Tài khoản không tồn tại");
                    return;
                }
            }
        }
        public override Task TokenEndpoint(OAuthTokenEndpointContext context)
        {
            foreach (KeyValuePair<string, string> property in context.Properties.Dictionary)
            {
                context.AdditionalResponseParameters.Add(property.Key, property.Value);
            }
            return Task.FromResult<object>(null);
        }
    }
    public class AppUserAsync
    {
        public string UserName { get; set; }
        public bool Status { get; set; }
        public DateTime NgayHetHan { get; set; }
        public bool LockoutEnabled { get; set; }
        public int AccessFailedCount { get; set; }
        public DateTime LockoutEndDateUtc { get; set; }
        public bool isBlocked { get; set; }
    }
}