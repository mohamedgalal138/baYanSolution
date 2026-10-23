using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Common.Services
{
    public static class StringExtensions
    {
        public static string NormalizeText(this string Input)
        {
            if (string.IsNullOrEmpty(Input))
                return string.Empty;


            var text = Input.Trim();

            text = text.ToUpperInvariant();

            text = text
                .Replace('أ', 'ا')
                .Replace('إ', 'ا')
                .Replace('آ', 'ا')
                .Replace('ة', 'ه')
                .Replace('ى', 'ي');

            text = RemoveArabicTashkeel(text);

            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ");

            return text;
        }

        private static string RemoveArabicTashkeel(string text)
        {
            var tashkeel = new char[] { 'ً', 'ُ', 'ٌ', 'َ', 'ٍ', 'ِ', 'ّ', 'ْ' };
            foreach (var c in tashkeel)
            {
                text = text.Replace(c.ToString(), string.Empty);
            }
            return text;
        }
    }
}
