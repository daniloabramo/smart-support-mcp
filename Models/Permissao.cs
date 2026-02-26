using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Models
{
    public class Permissao : EntityBase
    {
        [Required]
        [StringLength(50)]
        public string? Descricao { get; set; }
    }
}
