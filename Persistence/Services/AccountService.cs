using Application.Common.Exceptions;
using Application.DTOs.Account;
using Application.Interfaces;
using Domain.Entities;
using Domain.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Persistence.Services
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtSettings _jwtSettings;

        public AccountService(UserManager<ApplicationUser> userManager, IOptions<JwtSettings> jwtSettings)
        {
            _userManager = userManager;
            _jwtSettings = jwtSettings.Value;
        }

        public async Task<TokensAutenticacionDto> ObtenerTokenAutenticacion(ApplicationUser usuario, IEnumerable<string> listaUrl)
        {
            JwtSecurityToken jwtToken = await GenerarJwtToken(usuario, listaUrl);
            var refreshToken = RandomTokenString();

            return new TokensAutenticacionDto()
            {
                RefreshToken = refreshToken,
                Token = new JwtSecurityTokenHandler().WriteToken(jwtToken)
            };
        }

        public async Task<TokensAutenticacionDto> ObtenerRefreshToken(string token, string refreshToken, bool ignoreExpiration = false)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_jwtSettings.Key);

            try
            {
                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidIssuer = _jwtSettings.Issuer,
                    ValidAudience = _jwtSettings.Audience,
                    ValidateLifetime = !ignoreExpiration,
                    ClockSkew = TimeSpan.Zero
                }, out _) ?? throw new HttpResponseException(401, "Token inválido.");

                var nuevoToken = GenerarJwtToken(principal.Claims);
                var nuevoRefreshToken = RandomTokenString();

                return new TokensAutenticacionDto()
                {
                    RefreshToken = refreshToken,
                    Token = new JwtSecurityTokenHandler().WriteToken(nuevoToken)
                };

            }
            catch (Exception)
            {
                throw new HttpResponseException(401, "Error al validar el token.");
            }
        }

        private JwtSecurityToken GenerarJwtToken(IEnumerable<Claim> claims)
        {
            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(_jwtSettings.DurationInMinutes),
                signingCredentials: signingCredentials
            );
            return jwtSecurityToken;
        }

        private async Task<JwtSecurityToken> GenerarJwtToken(ApplicationUser usuario, IEnumerable<string> listaUrl)
        {
            var userClaims = await _userManager.GetClaimsAsync(usuario);
            var roles = await _userManager.GetRolesAsync(usuario);

            string listaUrlJson = JsonSerializer.Serialize(listaUrl);
            var iiui = Guid.NewGuid().ToString().Replace("-","");

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Email),
                new Claim("rol", roles.FirstOrDefault()),
                new Claim("id", usuario.TenantId.ToString()),
                new Claim("iiui", iiui),
            }
            .Union(userClaims);

            var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

            var jwtSecurityToken = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.Now.AddMinutes(_jwtSettings.DurationInMinutes),
                signingCredentials: signingCredentials
            );
            return jwtSecurityToken;
        }

        private string RandomTokenString()
        {
            using var rngCryptoServiceProvider = new RNGCryptoServiceProvider();
            var randomBytes = new byte[40];
            rngCryptoServiceProvider.GetBytes(randomBytes);
            return BitConverter.ToString(randomBytes).Replace("-", "");
        }
    }
}
