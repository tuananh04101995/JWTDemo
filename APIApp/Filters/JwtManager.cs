using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Web;

namespace APIApp.Filters
{
    public static class JwtManager
    {
        /// <summary>
        /// Use the below code to generate symmetric Secret Key
        ///     var hmac = new HMACSHA256();
        ///     var key = Convert.ToBase64String(hmac.Key);
        /// </summary>
        //private const string Secret = "db3OIsj+BXE9NZDy0t8W3TcNekrF+2d/1sFnWG4HnV8TZY30iTOdtVWJG8abWvB1GlOgJuQZdcF2Luqm/hccMw==";
        private const string Secret = "Y2F0Y2hlciUyMHdvbmclMjBsb3ZlJTIwLm5ldA==";
        private const string Iss = "http://www.c-sharpcorner.com/members/catcher-wong";
        private const string Aud = "Catcher Wong";
        public static string GenerateToken(string username, int expireMinutes = 5)
        { 
            var now = DateTime.UtcNow; 
            var claims = new Claim[]
            {
                    new Claim(JwtRegisteredClaimNames.NameId, username),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(JwtRegisteredClaimNames.Iat, now.ToUniversalTime().ToString(), ClaimValueTypes.Integer64)
            };
            //
            var signingKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(Secret));
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = signingKey,
                ValidateIssuer = true,
                ValidIssuer = Iss,
                ValidateAudience = true,
                ValidAudience = Aud,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                RequireExpirationTime = true,

            };
            //SecurityTokenDescriptor
            var jwt = new JwtSecurityToken(
                issuer: Iss,
                audience: Aud,
                claims: claims,
                notBefore: now,
                expires: now.Add(TimeSpan.FromMinutes(expireMinutes)),
                signingCredentials: new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256)
            );
            var encodedJwt = new JwtSecurityTokenHandler().WriteToken(jwt);
            return encodedJwt;
            //var symmetricKey = Convert.FromBase64String(Secret);
            //var tokenHandler = new JwtSecurityTokenHandler();
            //var now = DateTime.UtcNow;
            //var tokenDescriptor = new SecurityTokenDescriptor
            //{
            //    Subject = new ClaimsIdentity(new[]
            //            {
            //                new Claim(ClaimTypes.Name, username)
            //            }),
            //    Expires = now.AddMinutes(Convert.ToInt32(expireMinutes)),
            //    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(symmetricKey), SecurityAlgorithms.HmacSha256Signature)
            //};
            //SecurityToken securityToken = tokenHandler.CreateToken(tokenDescriptor);
            //var token = tokenHandler.WriteToken(securityToken);
            //return token;
        }

      

        public static ClaimsPrincipal GetPrincipal(string token)
        {
            try
            {
                //var tokenHandler = new JwtSecurityTokenHandler();
                //var jwtToken = tokenHandler.ReadToken(token) as JwtSecurityToken;

                //if (jwtToken == null)
                //    return null;

                //var symmetricKey = Convert.FromBase64String(Secret); 
                //var validationParameters = new TokenValidationParameters()
                //{
                //    RequireExpirationTime = true,
                //    ValidateIssuer = false,
                //    ValidateAudience = false,
                //    IssuerSigningKey = new SymmetricSecurityKey(symmetricKey)
                //};
                //var principal = tokenHandler.ValidateToken(token, validationParameters, out _); 
                //return principal;

                var tokenHandler = new JwtSecurityTokenHandler();
                var jwtToken = tokenHandler.ReadToken(token) as JwtSecurityToken;

                if (jwtToken == null)
                    return null;

                var signingKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(Secret));
                var tokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = signingKey,
                    ValidateIssuer = true,
                    ValidIssuer = Iss,
                    ValidateAudience = true,
                    ValidAudience = Aud,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    RequireExpirationTime = true
                };
                var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out _);
                return principal;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static bool ValidateTokenJwt(string token, out string username)
        {
            username = null;

            var simplePrinciple = JwtManager.GetPrincipal(token);
            var identity = simplePrinciple?.Identity as ClaimsIdentity;

            if (identity == null)
                return false;

            if (!identity.IsAuthenticated)
                return false;

            var usernameClaim = identity.FindFirst(ClaimTypes.Name);
            username = usernameClaim?.Value;

            if (string.IsNullOrEmpty(username))
                return false;
            // More validate to check whether username exists in system 
            return true;
        }

        public static bool ValidateTokenJwt_New(string token, out string username)
        {
            username = null;

            var simplePrinciple = JwtManager.GetPrincipal(token);
            var identity = simplePrinciple?.Identity as ClaimsIdentity;

            if (identity == null)
                return false;

            if (!identity.IsAuthenticated)
                return false;

            var usernameClaim = identity.FindFirst(ClaimTypes.Name);
            username = usernameClaim?.Value;

            if (string.IsNullOrEmpty(username))
                return false;
            // More validate to check whether username exists in system 
            return true;
        }

    }
}