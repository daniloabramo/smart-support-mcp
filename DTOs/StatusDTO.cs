namespace HelpDesk.DTOs
{
    public class StatusDTO
    {
        public int? Id { get; set; }
        public DateTime? DataCadastro { get; set; }
        public bool? Ativo { get; set; }
        public string? Descricao { get; set; }
    }
}
