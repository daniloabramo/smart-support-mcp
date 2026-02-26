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
    public class TicketController : ControllerBase
    {
        private readonly HelpDeskContext _context;
        public TicketController(HelpDeskContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TicketDTO>>> GetAll(
            [FromQuery] int? id = null,
            [FromQuery] string? titulo = null,
            [FromQuery] int? fkUsuarioSolicitante = null,
            [FromQuery] int? fkStatus = null,
            [FromQuery] int? fkCategoria = null,
            [FromQuery] int? fkSetor = null,
            [FromQuery] int? fkPrioridade = null,
            [FromQuery] DateTime? dataInicio = null,
            [FromQuery] DateTime? dataFim = null)
        {
            IQueryable<Ticket> query = _context.Set<Ticket>()
                .Include(t => t.UsuarioSolicitante)
                .Include(t => t.Status)
                .Include(t => t.Categoria)
                .Include(t => t.Setor)
                .Include(t => t.Prioridade)
                .AsNoTracking();

            if (id.HasValue)
                query = query.Where(t => t.Id == id.Value);

            if (!string.IsNullOrWhiteSpace(titulo))
                query = query.Where(t => t.Titulo.Contains(titulo));

            if (fkUsuarioSolicitante.HasValue)
                query = query.Where(t => t.FK_UsuarioSolicitante == fkUsuarioSolicitante.Value);

            if (fkStatus.HasValue)
                query = query.Where(t => t.FK_Status == fkStatus.Value);

            if (fkCategoria.HasValue)
                query = query.Where(t => t.FK_Categoria == fkCategoria.Value);

            if (fkSetor.HasValue)
                query = query.Where(t => t.FK_Setor == fkSetor.Value);

            if (fkPrioridade.HasValue)
                query = query.Where(t => t.FK_Prioridade == fkPrioridade.Value);

            if (dataInicio.HasValue)
                query = query.Where(t => t.DataCadastro >= dataInicio.Value);

            if (dataFim.HasValue)
                query = query.Where(t => t.DataCadastro <= dataFim.Value);

            var tickets = await query.ToListAsync();
            return Ok(tickets.Select(t => MapToDto(t)));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TicketDTO>> GetById(int id)
        {
            var ticket = await _context.Set<Ticket>()
                .Include(t => t.UsuarioSolicitante)
                .Include(t => t.Status)
                .Include(t => t.Categoria)
                .Include(t => t.Setor)
                .Include(t => t.Prioridade)
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);

            if (ticket == null)
                return NotFound(new { message = $"Ticket com ID {id} não encontrado" });

            return Ok(MapToDto(ticket));
        }


        [HttpPost]
        public async Task<ActionResult<TicketDTO>> Create([FromBody] TicketDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(dto.Titulo))
                return BadRequest(new { message = "Titulo é obrigatório" });

            if (!dto.FK_UsuarioSolicitante.HasValue)
                return BadRequest(new { message = "FK_UsuarioSolicitante é obrigatório" });

            if (!dto.FK_Status.HasValue)
                return BadRequest(new { message = "FK_Status é obrigatório" });

            if (!dto.FK_Categoria.HasValue)
                return BadRequest(new { message = "FK_Categoria é obrigatório" });

            if (!dto.FK_Setor.HasValue)
                return BadRequest(new { message = "FK_Setor é obrigatório" });

            if (!dto.FK_Prioridade.HasValue)
                return BadRequest(new { message = "FK_Prioridade é obrigatório" });

            dto = SanitizacaoHelper.SanitizarObjeto(dto);

            var ticket = MapToEntity(dto);
            ticket.DataCadastro = DateTime.Now;

            _context.Set<Ticket>().Add(ticket);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = ticket.Id },
                MapToDto(ticket));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TicketDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var ticket = await _context.Set<Ticket>().FindAsync(id);

            if (ticket == null)
                return NotFound(new { message = $"Ticket com ID {id} não encontrado" });

            dto = SanitizacaoHelper.SanitizarObjeto(dto);

            if (dto.Titulo != null)
            {
                ticket.Titulo = dto.Titulo;
            }

            if (dto.FK_UsuarioSolicitante.HasValue)
            {
                ticket.FK_UsuarioSolicitante = dto.FK_UsuarioSolicitante.Value;
            }

            if (dto.FK_Status.HasValue)
            {
                ticket.FK_Status = dto.FK_Status.Value;
            }

            if (dto.FK_Categoria.HasValue)
            {
                ticket.FK_Categoria = dto.FK_Categoria.Value;
            }

            if (dto.FK_Setor.HasValue)
            {
                ticket.FK_Setor = dto.FK_Setor.Value;
            }

            if (dto.FK_Prioridade.HasValue)
            {
                ticket.FK_Prioridade = dto.FK_Prioridade.Value;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Set<Ticket>().AnyAsync(t => t.Id == id))
                    return NotFound(new { message = $"Ticket com ID {id} não encontrado durante atualização" });
                else
                    throw;
            }

            return NoContent();
        }

        private TicketDTO MapToDto(Ticket entity)
        {
            return new TicketDTO
            {
                Id = entity.Id,
                DataCadastro = entity.DataCadastro,
                Titulo = entity.Titulo,
                FK_UsuarioSolicitante = entity.FK_UsuarioSolicitante,
                FK_Status = entity.FK_Status,
                FK_Categoria = entity.FK_Categoria,
                FK_Setor = entity.FK_Setor,
                FK_Prioridade = entity.FK_Prioridade,
                NomeUsuarioSolicitante = entity.UsuarioSolicitante?.Nome,
                DescricaoStatus = entity.Status?.Descricao,
                DescricaoCategoria = entity.Categoria?.Descricao,
                DescricaoSetor = entity.Setor?.Descricao,
                DescricaoPrioridade = entity.Prioridade?.Descricao
            };
        }


        private Ticket MapToEntity(TicketDTO dto)
        {
            return new Ticket
            {
                Titulo = dto.Titulo!,
                FK_UsuarioSolicitante = dto.FK_UsuarioSolicitante ?? 0,
                FK_Status = dto.FK_Status ?? 0,
                FK_Categoria = dto.FK_Categoria ?? 0,
                FK_Setor = dto.FK_Setor ?? 0,
                FK_Prioridade = dto.FK_Prioridade ?? 0
            };
        }
    }
}
