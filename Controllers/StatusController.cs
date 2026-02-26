using HelpDesk.Data;
using HelpDesk.DTOs;
using HelpDesk.Models;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusController : CrudControllerBase<Status, StatusDTO>
    {
        public StatusController(HelpDeskContext context) : base(context)
        {}
        protected override StatusDTO MapToDto(Status entity)
        {
            return new StatusDTO
            {
                Id = entity.Id,
                DataCadastro = entity.DataCadastro,
                Ativo = entity.Ativo,
                Descricao = entity.Descricao
            };
        }
        protected override Status MapToEntity(StatusDTO dto)
        {
            return new Status
            {
                Descricao = dto.Descricao
            };
        }

        protected override void UpdateEntity(Status entity, StatusDTO dto)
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
