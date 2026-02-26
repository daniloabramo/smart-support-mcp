namespace HelpDesk.DTOs
{
    public class AtendimentoBotAvaliacaoDTO
    {
        public int? Id { get; set; }
        public DateTime? DataCadastro { get; set; }
        public byte? Nota { get; set; }
        public int? FK_AtendimentoBotRegistro { get; set; } 
    }
}


