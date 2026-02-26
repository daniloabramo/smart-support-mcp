namespace HelpDesk.DTOs
{
    public class LoginRespostaDTO
    {
        public string Token { get; set; }
        public int UsuarioId { get; set; }
        public int PermissaoId { get; set; }
        public string Nome { get; set; }
        public DateTime Expiracao { get; set; }
    }
}
