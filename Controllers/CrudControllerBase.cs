using HelpDesk.Data;
using HelpDesk.Helpers;
using HelpDesk.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public abstract class CrudControllerBase<TEntity, TDto> : ControllerBase
        where TEntity : EntityBase
        where TDto : class
    {
        protected readonly HelpDeskContext _context;

        public CrudControllerBase(HelpDeskContext context)
        {
            _context = context;
        }

        protected abstract TDto MapToDto(TEntity entity);
        protected abstract TEntity MapToEntity(TDto dto);
        protected abstract void UpdateEntity(TEntity entity, TDto dto);
        [HttpGet]
        public virtual async Task<ActionResult<IEnumerable<TDto>>> GetAll(
            [FromQuery] int? id = null,
            [FromQuery] string? descricao = null,
            [FromQuery] bool? ativo = null,
            [FromQuery] DateTime? dataInicio = null,
            [FromQuery] DateTime? dataFim = null)
        {
            IQueryable<TEntity> query = _context.Set<TEntity>();

            query = FiltroHelper.AplicarFiltrosCompletos(
                query,
                id,
                descricao!,
                ativo,
                dataInicio,
                dataFim);

            var entities = await query.ToListAsync();
            return Ok(entities.Select(e => MapToDto(e)));
        }

        [HttpGet("{id}")]
        public virtual async Task<ActionResult<TDto>> GetById(int id)
        {
            var entity = await _context.Set<TEntity>().FindAsync(id);

            if (entity == null)
                return NotFound(new { message = $"Registro com ID {id} não encontrado" });

            return Ok(MapToDto(entity));
        }

        [HttpPost]
        public virtual async Task<ActionResult<TDto>> Create([FromBody] TDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            dto = SanitizacaoHelper.SanitizarObjeto(dto);

            var entity = MapToEntity(dto);
            entity.DataCadastro = DateTime.Now;
            entity.Ativo = true;

            _context.Set<TEntity>().Add(entity);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = entity.Id },
                MapToDto(entity));
        }

        [HttpPut("{id}")]
        public virtual async Task<IActionResult> Update(int id, [FromBody] TDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var entity = await _context.Set<TEntity>().FindAsync(id);

            if (entity == null)
                return NotFound(new { message = $"Registro com ID {id} não encontrado" });

            dto = SanitizacaoHelper.SanitizarObjeto(dto);

            UpdateEntity(entity, dto);
            _context.Entry(entity).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await EntityExists(id))
                    return NotFound(new { message = $"Registro com ID {id} não encontrado durante atualização" });
                else
                    throw;
            }

            return NoContent();
        }

        [HttpPatch("{id}/ativar")]
        public virtual async Task<IActionResult> ToggleAtivo(int id, [FromBody] bool ativo)
        {
            var entity = await _context.Set<TEntity>().FindAsync(id);

            if (entity == null)
                return NotFound(new { message = $"Registro com ID {id} não encontrado" });

            entity.Ativo = ativo;
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Status alterado para {(ativo ? "ativo" : "inativo")}" });
        }

        protected async Task<bool> EntityExists(int id)
        {
            return await _context.Set<TEntity>().AnyAsync(e => e.Id == id);
        }
    }
}
