using System.Collections.Generic;
using System.Linq;

namespace UkrainianVocative
{
    /// <summary>
    /// Converts Latin transliterations to Ukrainian Cyrillic.
    /// Generates multiple variants to handle ambiguities in transliteration.
    /// </summary>
    public static class ReverseTransliterator
    {
        private const int MaxVariants = 1000;

        /// <summary>
        /// Generates all possible Ukrainian Cyrillic variants from Latin transliteration.
        /// Handles ambiguities by returning multiple options.
        /// </summary>
        public static IEnumerable<string> TransliterateAll(string latin)
        {
            if (string.IsNullOrEmpty(latin))
            {
                yield return latin;
                yield break;
            }

            var s = latin.ToLowerInvariant();
            var count = 0;

            foreach (var result in GenerateVariants(s, 0, ""))
            {
                yield return result;
                if (++count >= MaxVariants)
                {
                    yield break;
                }
            }
        }

        /// <summary>
        /// Returns the first (most likely) Ukrainian Cyrillic variant from Latin transliteration.
        /// </summary>
        public static string Transliterate(string latin)
        {
            return TransliterateAll(latin).FirstOrDefault() ?? latin;
        }

        private static IEnumerable<string> GenerateVariants(string s, int pos, string current)
        {
            if (pos >= s.Length)
            {
                yield return current;
                yield break;
            }

            foreach (var (advance, replacements) in GetOptionsAt(s, pos))
            {
                foreach (var r in replacements)
                {
                    foreach (var result in GenerateVariants(s, pos + advance, current + r))
                    {
                        yield return result;
                    }
                }
            }
        }

        private static IEnumerable<(int advance, string[] replacements)> GetOptionsAt(string s, int pos)
        {
            // 4-char sequences
            if (pos + 4 <= s.Length)
            {
                var four = s.Substring(pos, 4);
                switch (four)
                {
                    case "shch": yield return (4, ["щ"]); break;
                }
            }

            // 3-char sequences
            if (pos + 3 <= s.Length)
            {
                var three = s.Substring(pos, 3);
                switch (three)
                {
                    case "sch": yield return (3, ["щ"]); break;
                }
            }

            // 2-char sequences
            if (pos + 2 <= s.Length)
            {
                var two = s.Substring(pos, 2);
                switch (two)
                {
                    case "zh": yield return (2, ["ж"]); break;
                    case "kh": yield return (2, ["х"]); break;
                    case "ch": yield return (2, ["ч"]); break;
                    case "sh": yield return (2, ["ш"]); break;
                    case "ts": yield return (2, ["ц"]); break;
                    case "yu": yield return (2, ["ю"]); break;
                    case "ya": yield return (2, ["я", "ья"]); break;
                    case "yi": yield return (2, ["ї"]); break;
                    case "ye": yield return (2, ["є"]); break;
                    case "ia": yield return (2, ["я", "ія", "ья"]); break;
                    case "iu": yield return (2, ["ю"]); break;
                    case "ie": yield return (2, ["є"]); break;
                    case "ju": yield return (2, ["ю"]); break;
                    case "ja": yield return (2, ["я"]); break;
                    case "lu": yield return (2, ["лю"]); break;
                }
            }

            // Single character
            var c = s[pos];
            yield return c switch
            {
                'a' => (1, ["а"]),
                'b' => (1, ["б"]),
                'c' => (1, ["ц", "к", "с"]),
                'd' => (1, ["д"]),
                'e' => (1, ["е", "є"]),
                'f' => (1, ["ф"]),
                'g' => (1, ["г", "ґ"]),
                'h' => (1, ["г"]),
                'i' => (1, ["і", "и", "й", "ь"]),
                'j' => (1, ["й", "ь"]),
                'k' => (1, ["к"]),
                'l' => (1, ["л", "ль"]),
                'm' => (1, ["м"]),
                'n' => (1, ["н"]),
                'o' => (1, ["о"]),
                'p' => (1, ["п"]),
                'q' => (1, ["к"]),
                'r' => (1, ["р"]),
                's' => (1, ["с"]),
                't' => (1, ["т"]),
                'u' => (1, ["у"]),
                'v' => (1, ["в"]),
                'w' => (1, ["в"]),
                'x' => (1, ["кс"]),
                'y' => (1, ["и", "й", "ь", "ий"]),
                'z' => (1, ["з"]),
                _ => (1, [c.ToString()])
            };
        }
    }
}
