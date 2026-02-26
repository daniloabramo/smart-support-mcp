using HelpDesk.Data;
using HelpDesk.DTOs;
using HelpDesk.Models;
using Microsoft.AspNetCore.Mvc;

namespace HelpDesk.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PermissaoController : CrudControllerBase<Permissao, PermissaoDTO>
    {
        public PermissaoController(HelpDeskContext context) : base(context)
        {}
        protected override PermissaoDTO MapToDto(Permissao entity)
        {
            return new PermissaoDTO
            {
                Id = entity.Id,
                DataCadastro = entity.DataCadastro,
                Ativo = entity.Ativo,
                Descricao = entity.Descricao
            };
        }
        protected override Permissao MapToEntity(PermissaoDTO dto)
        {
            return new Permissao
            {
                Descricao = dto.Descricao
            };
        }
        protected override void UpdateEntity(Permissao entity, PermissaoDTO dto)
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
