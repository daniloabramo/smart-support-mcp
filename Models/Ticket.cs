using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Models
{
    public class Ticket
    {
        [Key]
        public int Id { get; set; }

        public DateTime DataCadastro { get; set; }

        [Required]
        [StringLength(60)]
        public string Titulo { get; set; }

        [Required]
        public int FK_UsuarioSolicitante { get; set; }

        [Required]
        public int FK_Status { get; set; }

        [Required]
        public int FK_Categoria { get; set; }

        [Required]
        public int FK_Setor { get; set; }

        [Required]
        public int FK_Prioridade { get; set; }

        [ForeignKey("FK_UsuarioSolicitante")]
        public virtual Usuario? UsuarioSolicitante { get; set; }

        [ForeignKey("FK_Status")]
        public virtual Status? Status { get; set; }

        [ForeignKey("FK_Categoria")]
        public virtual Categoria? Categoria { get; set; }

        [ForeignKey("FK_Setor")]
        public virtual Setor? Setor { get; set; }

        [ForeignKey("FK_Prioridade")]
        public virtual Prioridade? Prioridade { get; set; }
    }
}
