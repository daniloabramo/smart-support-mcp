namespace HelpDesk.DTOs
{
    public class TicketDTO
    {
        public int? Id { get; set; }
        public DateTime? DataCadastro { get; set; }
        public string? Titulo { get; set; }
        public int? FK_UsuarioSolicitante { get; set; }
        public int? FK_Status { get; set; }
        public int? FK_Categoria { get; set; }
        public int? FK_Setor { get; set; }
        public int? FK_Prioridade { get; set; }

        public string? NomeUsuarioSolicitante { get; set; }
        public string? DescricaoStatus { get; set; }
        public string? DescricaoCategoria { get; set; }
        public string? DescricaoSetor { get; set; }
        public string? DescricaoPrioridade { get; set; }
    }
}
