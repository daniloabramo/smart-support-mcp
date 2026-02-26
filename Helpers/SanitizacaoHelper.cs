using System.Text.Encodings.Web;
using System.Text.RegularExpressions;
using Ganss.Xss;

namespace HelpDesk.Helpers
{
    public static class SanitizacaoHelper
    {
        private static readonly HtmlSanitizer _htmlSanitizer = new HtmlSanitizer();
        public static string SanitizarHtml(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return _htmlSanitizer.Sanitize(input);
        }
        public static string CodificarHtml(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return HtmlEncoder.Default.Encode(input);
        }
        public static string RemoverScripts(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            input = Regex.Replace(input, @"<script[^>]*>.*?</script>",
                string.Empty, RegexOptions.IgnoreCase | RegexOptions.Singleline);

            input = Regex.Replace(input, @"\s*on\w+\s*=\s*[""'][^""']*[""']",
                string.Empty, RegexOptions.IgnoreCase);

            input = Regex.Replace(input, @"javascript\s*:",
                string.Empty, RegexOptions.IgnoreCase);

            return input;
        }
        public static string SanitizarTexto(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            input = input.Trim();
            input = Regex.Replace(input, @"[\x00-\x08\x0B\x0C\x0E-\x1F]", string.Empty);
            input = HtmlEncoder.Default.Encode(input);

            return input;
        }
        public static string SanitizarParaSQL(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            input = input.Replace("'", "''"); 
            input = input.Replace("--", "");  
            input = input.Replace(";", "");  
            input = input.Replace("/*", "");  
            input = input.Replace("*/", "");  
            input = input.Replace("xp_", "");  
            input = input.Replace("sp_", "");  

            return input.Trim();
        }

        public static string SanitizarEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
                return email;

            email = email.Trim().ToLower();

            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

            if (!emailRegex.IsMatch(email))
                throw new ArgumentException("Email inválido");

            return HtmlEncoder.Default.Encode(email);
        }
        public static string SanitizarUrl(string url)
        {
            if (string.IsNullOrEmpty(url))
                return url;

            url = url.Trim();

            if (url.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase) ||
                url.StartsWith("data:", StringComparison.OrdinalIgnoreCase) ||
                url.StartsWith("vbscript:", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("URL com protocolo não permitido");
            }

            return UrlEncoder.Default.Encode(url);
        }
        public static string SanitizarNumero(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            return Regex.Replace(input, @"[^\d,.]", string.Empty);
        }
        public static string SanitizarPorTipo(string input, TipoSanitizacao tipo)
        {
            return tipo switch
            {
                TipoSanitizacao.Html => SanitizarHtml(input),
                TipoSanitizacao.Texto => SanitizarTexto(input),
                TipoSanitizacao.Email => SanitizarEmail(input),
                TipoSanitizacao.Url => SanitizarUrl(input),
                TipoSanitizacao.Numero => SanitizarNumero(input),
                TipoSanitizacao.SQL => SanitizarParaSQL(input),
                _ => CodificarHtml(input)
            };
        }
        public static T SanitizarObjeto<T>(T obj) where T : class
        {
            if (obj == null)
                return obj;

            var properties = typeof(T).GetProperties()
                .Where(p => p.PropertyType == typeof(string) && p.CanWrite);

            foreach (var property in properties)
            {
                var value = property.GetValue(obj) as string;
                if (!string.IsNullOrEmpty(value))
                {
                    var sanitized = SanitizarTexto(value);
                    property.SetValue(obj, sanitized);
                }
            }
            return obj;
        }
    }
    public enum TipoSanitizacao
    {
        Html,
        Texto,
        Email,
        Url,
        Numero,
        SQL
    }
}
