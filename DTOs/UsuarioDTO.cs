namespace HelpDesk.DTOs
{
    public class UsuarioDTO
    {
        public int? Id { get; set; }
        public DateTime? DataCadastro { get; set; }
        public bool? Status { get; set; }
        public string? Matricula { get; set; }
        public string? Nome { get; set; }
        public string? Sobrenome { get; set; }
        public string? Apelido { get; set; }
        public string? EmailCorporativo { get; set; }
        public string? CelularCorporativo { get; set; }
        public string? Tipo { get; set; }
        public string? Senha { get; set; }
        public int? FK_Setor { get; set; }
        public int? FK_Permissao { get; set; }
    }
}
