using HelpDesk.Data;
using HelpDesk.DTOs;
using HelpDesk.Models;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SetorController : CrudControllerBase<Setor, SetorDTO>
    {
        public SetorController(HelpDeskContext context) : base(context)
        {}
        protected override SetorDTO MapToDto(Setor entity)
        {
            return new SetorDTO
            {
                Id = entity.Id,
                DataCadastro = entity.DataCadastro,
                Ativo = entity.Ativo,
                Descricao = entity.Descricao
            };
        }
        protected override Setor MapToEntity(SetorDTO dto)
        {
            return new Setor
            {
                Descricao = dto.Descricao
            };
        }
        protected override void UpdateEntity(Setor entity, SetorDTO dto)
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
