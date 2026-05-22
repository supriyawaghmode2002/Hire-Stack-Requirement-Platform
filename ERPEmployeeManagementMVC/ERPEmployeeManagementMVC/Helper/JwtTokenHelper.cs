using System.IdentityModel.Tokens.Jwt;
using System.Linq;

namespace ErpEmployeeDbContext.Web.Helpers
{
    public static class JwtTokenHelper
    {
        public static string GetRoleFromToken(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            return jwtToken.Claims.First(x => x.Type == "role").Value;
        }

        public static string GetUserIdFromToken(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            return jwtToken.Claims.First(x => x.Type == "nameid").Value;
        }

        public static string GetEmailFromToken(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);
            return jwtToken.Claims.First(x => x.Type == "email").Value;
        }
    }
}