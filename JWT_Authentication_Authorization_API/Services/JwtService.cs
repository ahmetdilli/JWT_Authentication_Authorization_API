using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace JWT_Authentication_Authorization_API.Services
{
    public class JwtService
    {
        private readonly IConfiguration _config;
        public JwtService(IConfiguration config)
        {
            _config = config;
        }

        public string GenerateToken(string userId, string userName, bool isAdmin = false)
        {
            // 1. appsettings.json içerisindeki JWT ayarlarını oku
            var jwtSettings = _config.GetSection("Jwt");

            var key = jwtSettings["Key"];
            var issuer = jwtSettings["Issuer"];
            var audience = jwtSettings["Audience"];
            var expires = jwtSettings.GetValue<int>("Expires");

            if (string.IsNullOrWhiteSpace(audience) ||
                string.IsNullOrWhiteSpace(key) ||
                string.IsNullOrWhiteSpace(issuer) ||
                 expires <= 0)
            {
                throw new Exception("JWT settings are not configured properly.");
            }

            // 2. Token içerisinde taşınacak claim'leri oluştur
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, userId),
                new(ClaimTypes.Name, userName),
                new(JwtRegisteredClaimNames.Iss, issuer),
                new(JwtRegisteredClaimNames.Aud, audience),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            //Eğer admin kullanici ise, claim listesine admin rolünü ve isProduct Claim ini ekledik
            if (isAdmin)
            {
                claims.Add(new(ClaimTypes.Role, "Admin"));
                claims.Add(new("isProduct", "true"));
            }

            // 3. Gizli anahtarı oluştur
            var securityKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(key));

            // 4. İmzalama algoritmasını belirle
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // 5. JWT token'ı oluştur
            var token = new JwtSecurityToken(issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(expires),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
