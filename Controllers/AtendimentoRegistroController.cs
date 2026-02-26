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
    public class AtendimentoRegistroController : ControllerBase
    {
        private readonly HelpDeskContext _context;

        public AtendimentoRegistroController(HelpDeskContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AtendimentoRegistroDTO>>> GetAll(
            [FromQuery] int? id = null,
            [FromQuery] int? fkTicket = null,
            [FromQuery] int? fkTecnico = null,
            [FromQuery] int? fkAtendimentoCanal = null,
            [FromQuery] DateTime? dataInicio = null,
            [FromQuery] DateTime? dataFim = null,
            [FromQuery] DateTime? dataConclusaoInicio = null,
            [FromQuery] DateTime? dataConclusaoFim = null)
        {
            IQueryable<AtendimentoRegistro> query = _context.Set<AtendimentoRegistro>().AsNoTracking();

            if (id.HasValue)
                query = query.Where(a => a.Id == id.Value);

            if (fkTicket.HasValue)
                query = query.Where(a => a.FK_Ticket == fkTicket.Value);

            if (fkTecnico.HasValue)
                query = query.Where(a => a.FK_Tecnico == fkTecnico.Value);

            if (fkAtendimentoCanal.HasValue)
                query = query.Where(a => a.FK_AtendimentoCanal == fkAtendimentoCanal.Value);

            if (dataInicio.HasValue)
                query = query.Where(a => a.DataCadastro >= dataInicio.Value);

            if (dataFim.HasValue)
                query = query.Where(a => a.DataCadastro <= dataFim.Value);

            if (dataConclusaoInicio.HasValue)
                query = query.Where(a => a.DataConclusao >= dataConclusaoInicio.Value);

            if (dataConclusaoFim.HasValue)
                query = query.Where(a => a.DataConclusao <= dataConclusaoFim.Value);

            var registros = await query.ToListAsync();
            return Ok(registros.Select(r => MapToDto(r)));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AtendimentoRegistroDTO>> GetById(int id)
        {
            var registro = await _context.Set<AtendimentoRegistro>()
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (registro == null)
                return NotFound(new { message = $"Atendimento com ID {id} não encontrado" });

            return Ok(MapToDto(registro));
        }

        [HttpPost]
        public async Task<ActionResult<AtendimentoRegistroDTO>> Create([FromBody] AtendimentoRegistroDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!dto.FK_Ticket.HasValue)
                return BadRequest(new { message = "FK_Ticket é obrigatório" });

            if (!dto.FK_Tecnico.HasValue)
                return BadRequest(new { message = "FK_Tecnico é obrigatório" });

            if (!dto.FK_AtendimentoCanal.HasValue)
                return BadRequest(new { message = "FK_AtendimentoCanal é obrigatório" });

            dto = SanitizacaoHelper.SanitizarObjeto(dto);

            var registro = MapToEntity(dto);
            registro.DataCadastro = DateTime.Now;

            _context.Set<AtendimentoRegistro>().Add(registro);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = registro.Id },
                MapToDto(registro));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AtendimentoRegistroDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var registro = await _context.Set<AtendimentoRegistro>().FindAsync(id);

            if (registro == null)
                return NotFound(new { message = $"Atendimento com ID {id} não encontrado" });

            dto = SanitizacaoHelper.SanitizarObjeto(dto);

            if (dto.ResumoAtendimento != null)
            {
                registro.ResumoAtendimento = dto.ResumoAtendimento;
            }

            if (dto.DataConclusao.HasValue)
            {
                registro.DataConclusao = dto.DataConclusao;
            }

            if (dto.FK_Ticket.HasValue)
            {
                registro.FK_Ticket = dto.FK_Ticket.Value;
            }

            if (dto.FK_Tecnico.HasValue)
            {
                registro.FK_Tecnico = dto.FK_Tecnico.Value;
            }

            if (dto.FK_AtendimentoCanal.HasValue)
            {
                registro.FK_AtendimentoCanal = dto.FK_AtendimentoCanal.Value;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Set<AtendimentoRegistro>().AnyAsync(a => a.Id == id))
                    return NotFound(new { message = $"Atendimento com ID {id} não encontrado durante atualização" });
                else
                    throw;
            }

            return NoContent();
        }
        private AtendimentoRegistroDTO MapToDto(AtendimentoRegistro entity)
        {
            return new AtendimentoRegistroDTO
            {
                Id = entity.Id,
                DataCadastro = entity.DataCadastro,
                ResumoAtendimento = entity.ResumoAtendimento,
                DataConclusao = entity.DataConclusao,
                FK_Ticket = entity.FK_Ticket,
                FK_Tecnico = entity.FK_Tecnico,
                FK_AtendimentoCanal = entity.FK_AtendimentoCanal
            };
        }

        private AtendimentoRegistro MapToEntity(AtendimentoRegistroDTO dto)
        {
            return new AtendimentoRegistro
            {
                ResumoAtendimento = dto.ResumoAtendimento,
                DataConclusao = dto.DataConclusao,
                FK_Ticket = dto.FK_Ticket ?? 0,
                FK_Tecnico = dto.FK_Tecnico ?? 0,
                FK_AtendimentoCanal = dto.FK_AtendimentoCanal ?? 0
            };
        }
    }
}
