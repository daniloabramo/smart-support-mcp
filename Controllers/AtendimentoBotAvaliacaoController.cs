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
    public class AtendimentoBotAvaliacaoController : ControllerBase
    {
        private readonly HelpDeskContext _context;

        public AtendimentoBotAvaliacaoController(HelpDeskContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AtendimentoBotAvaliacaoDTO>>> GetAll(
            [FromQuery] int? id = null,
            [FromQuery] int? fkAtendimentoBotRegistro = null,
            [FromQuery] byte? notaMinima = null,
            [FromQuery] byte? notaMaxima = null,
            [FromQuery] DateTime? dataInicio = null,
            [FromQuery] DateTime? dataFim = null)
        {
            IQueryable<AtendimentoBotAvaliacao> query = _context.Set<AtendimentoBotAvaliacao>().AsNoTracking();

            if (id.HasValue)
                query = query.Where(a => a.Id == id.Value);

            if (fkAtendimentoBotRegistro.HasValue)
                query = query.Where(a => a.FK_AtendimentoBotRegistro == fkAtendimentoBotRegistro.Value);

            if (notaMinima.HasValue)
                query = query.Where(a => a.Nota >= notaMinima.Value);

            if (notaMaxima.HasValue)
                query = query.Where(a => a.Nota <= notaMaxima.Value);

            if (dataInicio.HasValue)
                query = query.Where(a => a.DataCadastro >= dataInicio.Value);

            if (dataFim.HasValue)
                query = query.Where(a => a.DataCadastro <= dataFim.Value);

            var avaliacoes = await query.ToListAsync();
            return Ok(avaliacoes.Select(a => MapToDto(a)));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AtendimentoBotAvaliacaoDTO>> GetById(int id)
        {
            var avaliacao = await _context.Set<AtendimentoBotAvaliacao>()
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (avaliacao == null)
                return NotFound(new { message = $"Avaliação com ID {id} não encontrada" });

            return Ok(MapToDto(avaliacao));
        }

        [HttpPost]
        public async Task<ActionResult<AtendimentoBotAvaliacaoDTO>> Create([FromBody] AtendimentoBotAvaliacaoDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.Nota.HasValue && (dto.Nota < 1 || dto.Nota > 5))
                return BadRequest(new { message = "A nota deve estar entre 1 e 5" });

            dto = SanitizacaoHelper.SanitizarObjeto(dto);

            var avaliacao = MapToEntity(dto);
            avaliacao.DataCadastro = DateTime.Now;

            _context.Set<AtendimentoBotAvaliacao>().Add(avaliacao);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = avaliacao.Id },
                MapToDto(avaliacao));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AtendimentoBotAvaliacaoDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.Nota.HasValue && (dto.Nota < 1 || dto.Nota > 5))
                return BadRequest(new { message = "A nota deve estar entre 1 e 5" });

            var avaliacao = await _context.Set<AtendimentoBotAvaliacao>().FindAsync(id);

            if (avaliacao == null)
                return NotFound(new { message = $"Avaliação com ID {id} não encontrada" });

            dto = SanitizacaoHelper.SanitizarObjeto(dto);

            if (dto.Nota.HasValue)
            {
                avaliacao.Nota = dto.Nota;
            }

            if (dto.FK_AtendimentoBotRegistro.HasValue)  
            {
                avaliacao.FK_AtendimentoBotRegistro = dto.FK_AtendimentoBotRegistro.Value;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Set<AtendimentoBotAvaliacao>().AnyAsync(a => a.Id == id))
                    return NotFound(new { message = $"Avaliação com ID {id} não encontrada durante atualização" });
                else
                    throw;
            }

            return NoContent();
        }
        private AtendimentoBotAvaliacaoDTO MapToDto(AtendimentoBotAvaliacao entity)
        {
            return new AtendimentoBotAvaliacaoDTO
            {
                Id = entity.Id,
                DataCadastro = entity.DataCadastro,
                Nota = entity.Nota,
                FK_AtendimentoBotRegistro = entity.FK_AtendimentoBotRegistro
            };
        }
        private AtendimentoBotAvaliacao MapToEntity(AtendimentoBotAvaliacaoDTO dto)
        {
            return new AtendimentoBotAvaliacao
            {
                Nota = dto.Nota ?? 0, 
                FK_AtendimentoBotRegistro = dto.FK_AtendimentoBotRegistro ?? 0 
            };
        }
    }
}

