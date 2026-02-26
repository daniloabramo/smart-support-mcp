using HelpDesk.Data;
using HelpDesk.DTOs;
using HelpDesk.Models;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PrioridadeController : CrudControllerBase<Prioridade, PrioridadeDTO>
    {
        public PrioridadeController(HelpDeskContext context) : base(context)
        {}
        protected override PrioridadeDTO MapToDto(Prioridade entity)
        {
            return new PrioridadeDTO
            {
                Id = entity.Id,
                DataCadastro = entity.DataCadastro,
                Ativo = entity.Ativo,
                Descricao = entity.Descricao,
                NivelPrioridade = entity.NivelPrioridade
            };
        }
        protected override Prioridade MapToEntity(PrioridadeDTO dto)
        {
            return new Prioridade
            {
                Descricao = dto.Descricao,
                NivelPrioridade = dto.NivelPrioridade ?? 0
            };
        }
        protected override void UpdateEntity(Prioridade entity, PrioridadeDTO dto)
        {
            if (dto.Descricao != null)
            {
                entity.Descricao = dto.Descricao;
            }

            if (dto.NivelPrioridade.HasValue)
            {
                entity.NivelPrioridade = dto.NivelPrioridade.Value;
            }
            if (dto.Ativo.HasValue)
            {
                entity.Ativo = dto.Ativo.Value;
            }
        }
    }
}
