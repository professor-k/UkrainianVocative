using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace UkrainianVocative
{
    /// <summary>
    /// Converts first names to Ukrainian vocative case (кличний відмінок).
    /// Output is always Ukrainian Cyrillic in Pascal case.
    /// </summary>
    public class VocativeConverter
    {
        private readonly bool _convertRussian;
        private readonly bool _convertTransliterated;

        private static readonly Lazy<Dictionary<string, string>> _ukrainianVocative =
            new(() => LoadDictionary("UkrainianVocative.csv"));

        private static readonly Lazy<Dictionary<string, string>> _russianToUkrainian =
            new(() => LoadDictionary("RussianToUkrainian.csv"));

        private static Dictionary<string, string> UkrainianVocative => _ukrainianVocative.Value;
        private static Dictionary<string, string> RussianToUkrainian => _russianToUkrainian.Value;

        /// <summary>
        /// Default instance with Russian and transliterated conversion enabled.
        /// </summary>
        public static VocativeConverter Default { get; } = new(convertRussian: true, convertTransliterated: true);

        /// <summary>
        /// Instance that only converts Ukrainian names.
        /// </summary>
        public static VocativeConverter UkrainianOnly { get; } = new(convertRussian: false, convertTransliterated: false);

        /// <summary>
        /// Creates a new VocativeConverter with specified options.
        /// </summary>
        /// <param name="convertRussian">Convert Russian spelling to Ukrainian vocative.</param>
        /// <param name="convertTransliterated">Convert Latin transliterations to Ukrainian vocative.</param>
        public VocativeConverter(bool convertRussian = true, bool convertTransliterated = true)
        {
            _convertRussian = convertRussian;
            _convertTransliterated = convertTransliterated;
        }

        /// <summary>
        /// Converts a first name to Ukrainian vocative case.
        /// </summary>
        /// <param name="firstName">The first name in nominative case.</param>
        /// <returns>The name in Ukrainian vocative case, or the original name if not found.</returns>
        public string ToVocative(string firstName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                return firstName;
            }

            var trimmed = firstName.Trim();
            var key = StripApostrophes(trimmed);

            if (UkrainianVocative.TryGetValue(key, out var vocative))
            {
                return vocative;
            }

            if (_convertRussian
                && RussianToUkrainian.TryGetValue(key, out var ukrName)
                && UkrainianVocative.TryGetValue(StripApostrophes(ukrName), out vocative))
            {
                return vocative;
            }

            if (_convertTransliterated && HasLatin(key))
            {
                foreach (var reversed in ReverseTransliterator.TransliterateAll(key))
                {
                    if (UkrainianVocative.TryGetValue(reversed, out vocative))
                    {
                        return vocative;
                    }

                    if (_convertRussian
                        && RussianToUkrainian.TryGetValue(reversed, out ukrName)
                        && UkrainianVocative.TryGetValue(StripApostrophes(ukrName), out vocative))
                    {
                        return vocative;
                    }
                }
            }

            return firstName;
        }

        /// <summary>
        /// Checks if the name can be converted to vocative.
        /// </summary>
        public bool HasVocativeForm(string firstName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                return false;
            }

            var key = StripApostrophes(firstName.Trim());

            if (UkrainianVocative.ContainsKey(key))
            {
                return true;
            }

            if (_convertRussian
                && RussianToUkrainian.TryGetValue(key, out var ukrName)
                && UkrainianVocative.ContainsKey(StripApostrophes(ukrName)))
            {
                return true;
            }

            if (_convertTransliterated && HasLatin(key))
            {
                foreach (var reversed in ReverseTransliterator.TransliterateAll(key))
                {
                    if (UkrainianVocative.ContainsKey(reversed))
                    {
                        return true;
                    }

                    if (_convertRussian
                        && RussianToUkrainian.TryGetValue(reversed, out ukrName)
                        && UkrainianVocative.ContainsKey(StripApostrophes(ukrName)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Checks if the string contains at least one Latin character.
        /// </summary>
        private static bool HasLatin(string s)
        {
            return s.Any(c => c is >= 'a' and <= 'z' or >= 'A' and <= 'Z');
        }

        /// <summary>
        /// Strips all apostrophe-like characters for matching purposes.
        /// </summary>
        private static string StripApostrophes(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return s;
            }

            return s
                .Replace("'", "")           // U+0027 ASCII apostrophe
                .Replace("\u02BC", "")      // U+02BC modifier letter apostrophe
                .Replace("\u2019", "")      // U+2019 right single quotation mark
                .Replace("\u2018", "")      // U+2018 left single quotation mark
                .Replace("`", "")           // U+0060 grave accent
                .Replace("\"", "");         // U+0022 quotation mark (rare typo)
        }

        private static Dictionary<string, string> LoadDictionary(string resourceName)
        {
            var assembly = typeof(VocativeConverter).Assembly;
            var fullResourceName = $"UkrainianVocative.{resourceName}";

            using var stream = assembly.GetManifestResourceStream(fullResourceName);
            if (stream == null)
            {
                throw new InvalidOperationException($"Embedded resource '{fullResourceName}' not found.");
            }

            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            using var reader = new StreamReader(stream);

            reader.ReadLine(); // Skip header row

            string line;
            while ((line = reader.ReadLine()) != null)
            {
                var parts = line.Split(',');
                if (parts.Length == 2)
                {
                    result[StripApostrophes(parts[0])] = parts[1];
                }
            }

            return result;
        }
    }
}
