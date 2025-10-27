using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace email_rendszer
{
    internal class Stringing
    {
        public static string NormalizeWord(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            string normalized = input.ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();

            foreach (char c in normalized)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }

            string cleanedAscii = sb.ToString();

            cleanedAscii = new string(
                cleanedAscii.Where(ch => char.IsLetterOrDigit(ch))
                            .ToArray()
            );

            return cleanedAscii;
        }
    }
}
