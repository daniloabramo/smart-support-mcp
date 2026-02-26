using HelpDesk.Data;
using HelpDesk.DTOs;
using HelpDesk.Models;

namespace HelpDesk.Controllers
{
    public class AtendimentoCanalController : CrudControllerBase<AtendimentoCanal, AtendimentoCanalDTO>
    {
        public AtendimentoCanalController(HelpDeskContext context) : base(context)
        {
        }

        protected override AtendimentoCanalDTO MapToDto(AtendimentoCanal entity)
        {
            return new AtendimentoCanalDTO
            {
                Id = entity.Id,
                DataCadastro = entity.DataCadastro,
                Ativo = entity.Ativo,
                Descricao = entity.Descricao
            };
        }

        protected override AtendimentoCanal MapToEntity(AtendimentoCanalDTO dto)
        {
            return new AtendimentoCanal
            {
                Descricao = dto.Descricao
            };
        }

        protected override void UpdateEntity(AtendimentoCanal entity, AtendimentoCanalDTO dto)
        {
            if (dto.Descricao != null)
            {
                entity.Descricao = dto.Descricao;
            }
            if (dto.Ativo.HasValue)
            {
                entity.Ativo = dto.Ativo.Value;
            }
        }
    }
}
