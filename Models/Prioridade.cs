using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Models
{
    public class Prioridade : EntityBase
    {
        [Required]
        [StringLength(20)]
        public string? Descricao { get; set; }

        [Required]
        public int NivelPrioridade { get; set; }
    }
}
