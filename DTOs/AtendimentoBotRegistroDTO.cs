namespace HelpDesk.DTOs
{
    public class AtendimentoBotRegistroDTO
    {
        public int? Id { get; set; }
        public DateTime? DataCadastro { get; set; }
        public string? SolicitacaoUser { get; set; }
        public string? RespostaBot { get; set; }
        public int? FK_Ticket { get; set; }
        public int? FK_Tecnico { get; set; }
        public int? FK_AtendimentoCanal { get; set; }
    }
}
