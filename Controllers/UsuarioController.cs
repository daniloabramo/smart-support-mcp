using HelpDesk.Data;
using HelpDesk.DTOs;
using HelpDesk.Helpers;
using HelpDesk.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly HelpDeskContext _context;

        public UsuarioController(HelpDeskContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioDTO>>> GetAll(
            [FromQuery] int? id = null,
            [FromQuery] string? nome = null,
            [FromQuery] string? matricula = null,
            [FromQuery] bool? status = null,
            [FromQuery] int? fkSetor = null,
            [FromQuery] int? fkPermissao = null,
            [FromQuery] DateTime? dataInicio = null,
            [FromQuery] DateTime? dataFim = null)
        {
            IQueryable<Usuario> query = _context.Set<Usuario>().AsNoTracking();

            if (id.HasValue)
                query = query.Where(u => u.Id == id.Value);

            if (!string.IsNullOrWhiteSpace(nome))
                query = query.Where(u => u.Nome.Contains(nome) || u.Sobrenome.Contains(nome));

            if (!string.IsNullOrWhiteSpace(matricula))
                query = query.Where(u => u.Matricula.Contains(matricula));

            if (status.HasValue)
                query = query.Where(u => u.Status == status.Value);

            if (fkSetor.HasValue)
                query = query.Where(u => u.FK_Setor == fkSetor.Value);

            if (fkPermissao.HasValue)
                query = query.Where(u => u.FK_Permissao == fkPermissao.Value);

            if (dataInicio.HasValue)
                query = query.Where(u => u.DataCadastro >= dataInicio.Value);

            if (dataFim.HasValue)
                query = query.Where(u => u.DataCadastro <= dataFim.Value);

            var usuarios = await query.ToListAsync();
            return Ok(usuarios.Select(u => MapToDto(u)));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<UsuarioDTO>> GetById(int id)
        {
            var usuario = await _context.Set<Usuario>()
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == id);

            if (usuario == null)
                return NotFound(new { message = $"Usuário com ID {id} não encontrado" });

            return Ok(MapToDto(usuario));
        }

        [HttpPost]
        public async Task<ActionResult<UsuarioDTO>> Create([FromBody] UsuarioDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(dto.Matricula))
                return BadRequest(new { message = "Matrícula é obrigatória" });

            if (string.IsNullOrWhiteSpace(dto.Nome))
                return BadRequest(new { message = "Nome é obrigatório" });

            if (string.IsNullOrWhiteSpace(dto.Sobrenome))
                return BadRequest(new { message = "Sobrenome é obrigatório" });

            if (string.IsNullOrWhiteSpace(dto.EmailCorporativo))
                return BadRequest(new { message = "Email corporativo é obrigatório" });

            if (string.IsNullOrWhiteSpace(dto.Senha))
                return BadRequest(new { message = "Senha é obrigatória" });

            if (!dto.FK_Setor.HasValue)
                return BadRequest(new { message = "FK_Setor é obrigatório" });

            if (!dto.FK_Permissao.HasValue)
                return BadRequest(new { message = "FK_Permissao é obrigatória" });

            if (await _context.Set<Usuario>().AnyAsync(u => u.Matricula == dto.Matricula))
                return BadRequest(new { message = "Matrícula já cadastrada" });

            if (await _context.Set<Usuario>().AnyAsync(u => u.EmailCorporativo == dto.EmailCorporativo))
                return BadRequest(new { message = "Email corporativo já cadastrado" });

            dto = SanitizacaoHelper.SanitizarObjeto(dto);

            var usuario = MapToEntity(dto);
            usuario.DataCadastro = DateTime.Now;
            usuario.Status = true;

            _context.Set<Usuario>().Add(usuario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = usuario.Id },
                MapToDto(usuario));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UsuarioDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var usuario = await _context.Set<Usuario>().FindAsync(id);

            if (usuario == null)
                return NotFound(new { message = $"Usuário com ID {id} não encontrado" });

            if (dto.Matricula != null &&
                await _context.Set<Usuario>().AnyAsync(u => u.Matricula == dto.Matricula && u.Id != id))
                return BadRequest(new { message = "Matrícula já cadastrada para outro usuário" });

            if (dto.EmailCorporativo != null &&
                await _context.Set<Usuario>().AnyAsync(u => u.EmailCorporativo == dto.EmailCorporativo && u.Id != id))
                return BadRequest(new { message = "Email corporativo já cadastrado para outro usuário" });

            dto = SanitizacaoHelper.SanitizarObjeto(dto);

            if (!string.IsNullOrWhiteSpace(dto.Matricula))
            {
                usuario.Matricula = dto.Matricula;
            }

            if (!string.IsNullOrWhiteSpace(dto.Nome))
            {
                usuario.Nome = dto.Nome;
            }

            if (!string.IsNullOrWhiteSpace(dto.Sobrenome))
            {
                usuario.Sobrenome = dto.Sobrenome;
            }

            if (!string.IsNullOrWhiteSpace(dto.Apelido))
            {
                usuario.Apelido = dto.Apelido;
            }

            if (!string.IsNullOrWhiteSpace(dto.EmailCorporativo))
            {
                usuario.EmailCorporativo = dto.EmailCorporativo;
            }

            if (!string.IsNullOrWhiteSpace(dto.CelularCorporativo))
            {
                usuario.CelularCorporativo = dto.CelularCorporativo;
            }

            if (!string.IsNullOrWhiteSpace(dto.Tipo))
            {
                usuario.Tipo = dto.Tipo;
            }

            if (!string.IsNullOrWhiteSpace(dto.Senha))
            {
                usuario.Senha = dto.Senha;
            }

            if (dto.FK_Setor.HasValue)
            {
                usuario.FK_Setor = dto.FK_Setor.Value;
            }

            if (dto.FK_Permissao.HasValue)
            {
                usuario.FK_Permissao = dto.FK_Permissao.Value;
            }

            if (dto.Status.HasValue)
            {
                usuario.Status = dto.Status.Value;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Set<Usuario>().AnyAsync(u => u.Id == id))
                    return NotFound(new { message = $"Usuário com ID {id} não encontrado durante atualização" });
                else
                    throw;
            }

            return NoContent();
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> ToggleStatus(int id, [FromBody] bool status)
        {
            var usuario = await _context.Set<Usuario>().FindAsync(id);

            if (usuario == null)
                return NotFound(new { message = $"Usuário com ID {id} não encontrado" });

            usuario.Status = status;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Status alterado para {(status ? "ativo" : "inativo")}" });
        }

        private UsuarioDTO MapToDto(Usuario entity)
        {
            return new UsuarioDTO
            {
                Id = entity.Id,
                DataCadastro = entity.DataCadastro,
                Status = entity.Status,
                Matricula = entity.Matricula,
                Nome = entity.Nome,
                Sobrenome = entity.Sobrenome,
                Apelido = entity.Apelido,
                EmailCorporativo = entity.EmailCorporativo,
                CelularCorporativo = entity.CelularCorporativo,
                Tipo = entity.Tipo,
                Senha = entity.Senha,
                FK_Setor = entity.FK_Setor,
                FK_Permissao = entity.FK_Permissao
            };
        }

        private Usuario MapToEntity(UsuarioDTO dto)
        {
            return new Usuario
            {
                Matricula = dto.Matricula!,
                Nome = dto.Nome!,
                Sobrenome = dto.Sobrenome!,
                Apelido = dto.Apelido,
                EmailCorporativo = dto.EmailCorporativo!,
                CelularCorporativo = dto.CelularCorporativo,
                Tipo = dto.Tipo,
                Senha = dto.Senha!,
                FK_Setor = dto.FK_Setor ?? 0,
                FK_Permissao = dto.FK_Permissao ?? 0
            };
        }
    }
}
