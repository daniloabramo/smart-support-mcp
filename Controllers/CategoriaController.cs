using HelpDesk.Data;
using HelpDesk.DTOs;
using HelpDesk.Models;

namespace HelpDesk.Controllers
{
    public class CategoriaController : CrudControllerBase<Categoria, CategoriaDTO>
    {
        public CategoriaController(HelpDeskContext context) : base(context)
        {
        }

        protected override CategoriaDTO MapToDto(Categoria entity)
        {
            return new CategoriaDTO
            {
                Id = entity.Id,
                DataCadastro = entity.DataCadastro,
                Ativo = entity.Ativo,
                Descricao = entity.Descricao
            };
        }

        protected override Categoria MapToEntity(CategoriaDTO dto)
        {
            return new Categoria
            {
                Descricao = dto.Descricao
            };
        }

        protected override void UpdateEntity(Categoria entity, CategoriaDTO dto)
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
