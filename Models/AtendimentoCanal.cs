using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Models
{
    public class AtendimentoCanal : EntityBase
    {
        [Required]
        [StringLength(30)]
        public string? Descricao { get; set; }
    }
}
