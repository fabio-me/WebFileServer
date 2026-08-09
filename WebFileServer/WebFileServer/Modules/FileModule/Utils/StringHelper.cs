using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace WebFileServer.Modules.FileModule.Utils
{
    public static class StringHelper
    {
        public static string ToNormalizedKey(this string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            // Remove acentos
            value = value.Normalize(NormalizationForm.FormD);

            var builder = new StringBuilder();

            foreach (char c in value)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    builder.Append(c);
                }
            }

            value = builder.ToString().Normalize(NormalizationForm.FormC);

            // Remove caracteres especiais e espaços
            value = Regex.Replace(value, @"[^a-zA-Z0-9]", "");

            // Converte para minúsculas
            return value.ToLowerInvariant();
        }
    }
}
