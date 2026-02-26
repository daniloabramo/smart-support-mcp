using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Models
{
    public class AtendimentoRegistro
    {
        [Key]
        public int Id { get; set; }

        public DateTime DataCadastro { get; set; }

        [StringLength(1000)]
        public string? ResumoAtendimento { get; set; }

        public DateTime? DataConclusao { get; set; }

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

