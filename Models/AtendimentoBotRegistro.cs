using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Models
{
    public class AtendimentoBotRegistro
    {
        [Key]
        public int Id { get; set; }

        public DateTime DataCadastro { get; set; }

        [StringLength(560)]
        public string? SolicitacaoUser { get; set; }

        [StringLength(3000)]
        public string? RespostaBot { get; set; }

        [Required]
        public int FK_Ticket { get; set; }

        [Required]
        public int FK_Tecnico { get; set; }

        [Required]
        public int FK_AtendimentoCanal { get; set; }

        [ForeignKey("FK_Ticket")]
        public virtual Ticket? Ticket { get; set; }

        [ForeignKey("FK_Tecnico")]
        public virtual Usuario? Tecnico { get; set; }

        [ForeignKey("FK_AtendimentoCanal")]
        public virtual AtendimentoCanal? AtendimentoCanal { get; set; }
    }
}
