namespace HelpDesk.DTOs
{
    public class AtendimentoRegistroDTO
    {
        public int? Id { get; set; }
        public DateTime? DataCadastro { get; set; }
        public string? ResumoAtendimento { get; set; }
        public DateTime? DataConclusao { get; set; }
        public int? FK_Ticket { get; set; }
        public int? FK_Tecnico { get; set; }
        public int? FK_AtendimentoCanal { get; set; }
    }
}
