using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Models
{
    public class AtendimentoBotAvaliacao
    {
        [Key]
        public int Id { get; set; }

        public DateTime DataCadastro { get; set; }

        [Range(1, 5)]
        public byte? Nota { get; set; }

        [Required]
        public int FK_AtendimentoBotRegistro { get; set; }

        [ForeignKey("FK_AtendimentoBotRegistro")]
        public virtual AtendimentoBotRegistro? AtendimentoBotRegistro { get; set; }
    }
}
