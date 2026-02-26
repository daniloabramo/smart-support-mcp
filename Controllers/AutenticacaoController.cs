using HelpDesk.Data;
using HelpDesk.DTOs;
using HelpDesk.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HelpDesk.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AutenticacaoController : ControllerBase
    {
        private readonly HelpDeskContext _context;
        private readonly IConfiguration _configuration;

        public AutenticacaoController(HelpDeskContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<LoginRespostaDTO>> Login([FromBody] LoginRequisicaoDTO loginRequest)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(loginRequest.Matricula))
                return BadRequest(new { message = "Matrícula é obrigatória" });

            if (string.IsNullOrWhiteSpace(loginRequest.Senha))
                return BadRequest(new { message = "Senha é obrigatória" });

            var usuario = await _context.Set<Usuario>()
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.Matricula == loginRequest.Matricula &&
                    u.Status == true);

            if (usuario == null)
                return Unauthorized(new { message = "Matrícula ou senha inválidos" });

            if (usuario.Senha != loginRequest.Senha)
                return Unauthorized(new { message = "Matrícula ou senha inválidos" });

            var token = GenerateJwtToken(usuario);
            var expiracao = DateTime.UtcNow.AddHours(
                double.Parse(_configuration["Jwt:ExpirationHours"] ?? "8"));

            return Ok(new LoginRespostaDTO
            {
                Token = token,
                UsuarioId = usuario.Id,
                PermissaoId = usuario.FK_Permissao,
                Nome = $"{usuario.Nome} {usuario.Sobrenome}",
                Expiracao = expiracao
            });
        }

        private string GenerateJwtToken(Usuario usuario)
        {
            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim("UsuarioId", usuario.Id.ToString()),
                new Claim("PermissaoId", usuario.FK_Permissao.ToString()),
                new Claim(ClaimTypes.Name, usuario.Nome),
                new Claim("Matricula", usuario.Matricula),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"]!,
                audience: _configuration["Jwt:Audience"]!,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(
                    double.Parse(_configuration["Jwt:ExpirationHours"] ?? "8")),
                signingCredentials: credentials
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
