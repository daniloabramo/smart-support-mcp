using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HelpDesk.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        public DateTime DataCadastro { get; set; }

        public bool Status { get; set; }

        [Required]
        [StringLength(20)]
        public string Matricula { get; set; }

        [Required]
        [StringLength(100)]
        public string Nome { get; set; }

        [Required]
        [StringLength(100)]
        public string Sobrenome { get; set; }

        [StringLength(50)]
        public string? Apelido { get; set; }

        [Required]
        [StringLength(120)]
        [EmailAddress]
        public string EmailCorporativo { get; set; }

        [StringLength(20)]
        public string? CelularCorporativo { get; set; }

        [StringLength(20)]
        public string? Tipo { get; set; }

        [Required]
        [StringLength(255)]
        public string Senha { get; set; }

        [Required]
        public int FK_Setor { get; set; }

        [Required]
        public int FK_Permissao { get; set; }

        [ForeignKey("FK_Setor")]
        public virtual Setor? Setor { get; set; }

        [ForeignKey("FK_Permissao")]
        public virtual Permissao? Permissao { get; set; }
    }
}
