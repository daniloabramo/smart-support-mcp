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
    public class AtendimentoBotRegistroController : ControllerBase
    {
        private readonly HelpDeskContext _context;

        public AtendimentoBotRegistroController(HelpDeskContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AtendimentoBotRegistroDTO>>> GetAll(
            [FromQuery] int? id = null,
            [FromQuery] int? fkTicket = null,
            [FromQuery] int? fkTecnico = null,
            [FromQuery] int? fkAtendimentoCanal = null,
            [FromQuery] DateTime? dataInicio = null,
            [FromQuery] DateTime? dataFim = null)
        {
            IQueryable<AtendimentoBotRegistro> query = _context.Set<AtendimentoBotRegistro>().AsNoTracking();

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

            var registros = await query.ToListAsync();
            return Ok(registros.Select(r => MapToDto(r)));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AtendimentoBotRegistroDTO>> GetById(int id)
        {
            var registro = await _context.Set<AtendimentoBotRegistro>()
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (registro == null)
                return NotFound(new { message = $"Atendimento Bot com ID {id} não encontrado" });

            return Ok(MapToDto(registro));
        }

        [HttpPost]
        public async Task<ActionResult<AtendimentoBotRegistroDTO>> Create([FromBody] AtendimentoBotRegistroDTO dto)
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

            _context.Set<AtendimentoBotRegistro>().Add(registro);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = registro.Id },
                MapToDto(registro));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] AtendimentoBotRegistroDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var registro = await _context.Set<AtendimentoBotRegistro>().FindAsync(id);

            if (registro == null)
                return NotFound(new { message = $"Atendimento Bot com ID {id} não encontrado" });

            dto = SanitizacaoHelper.SanitizarObjeto(dto);

            if (dto.SolicitacaoUser != null)
                registro.SolicitacaoUser = dto.SolicitacaoUser;

            if (dto.RespostaBot != null)
                registro.RespostaBot = dto.RespostaBot;

            if (dto.FK_Ticket.HasValue)
                registro.FK_Ticket = dto.FK_Ticket.Value;

            if (dto.FK_Tecnico.HasValue)
                registro.FK_Tecnico = dto.FK_Tecnico.Value;

            if (dto.FK_AtendimentoCanal.HasValue)
                registro.FK_AtendimentoCanal = dto.FK_AtendimentoCanal.Value;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Set<AtendimentoBotRegistro>().AnyAsync(a => a.Id == id))
                    return NotFound(new { message = $"Atendimento Bot com ID {id} não encontrado durante atualização" });
                else
                    throw;
            }

            return NoContent();
        }
        private AtendimentoBotRegistroDTO MapToDto(AtendimentoBotRegistro entity)
        {
            return new AtendimentoBotRegistroDTO
            {
                Id = entity.Id,
                DataCadastro = entity.DataCadastro,
                SolicitacaoUser = entity.SolicitacaoUser,
                RespostaBot = entity.RespostaBot,
                FK_Ticket = entity.FK_Ticket,
                FK_Tecnico = entity.FK_Tecnico,
                FK_AtendimentoCanal = entity.FK_AtendimentoCanal
            };
        }

        private AtendimentoBotRegistro MapToEntity(AtendimentoBotRegistroDTO dto)
        {
            return new AtendimentoBotRegistro
            {
                SolicitacaoUser = dto.SolicitacaoUser,
                RespostaBot = dto.RespostaBot,
                FK_Ticket = dto.FK_Ticket ?? 0,
                FK_Tecnico = dto.FK_Tecnico ?? 0,
                FK_AtendimentoCanal = dto.FK_AtendimentoCanal ?? 0
            };
        }
    }
}
