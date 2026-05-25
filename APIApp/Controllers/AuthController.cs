using APIApp.Filters;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Claims;
using System.Text;
using System.Web.Http;

namespace APIApp.Controllers
{
    public class AuthController : ApiController
    {
        [HttpGet, AllowAnonymous, Route("api/auth")]
        public object auth_user(string user_name, string password)
        {
            try
            {
                if (user_name == "admin" && password == "admin")
                {
                    string token = JwtManager.GenerateToken(user_name,5);
                    return new { code = 1, msg = "", Token = token, RefreshToken = Guid.NewGuid() };
                }
                else
                {
                    return new { code = -1, msg = "sai thông tin đăng nhập" };
                }
            }
            catch (Exception ex)
            {
                return new { code = -1, msg = ex.Message };
            }
        }
    }
}