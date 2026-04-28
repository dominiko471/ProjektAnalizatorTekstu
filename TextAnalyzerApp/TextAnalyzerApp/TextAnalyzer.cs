using System;
using System.Linq;

namespace TextAnalyzerApp
{
    public class TextAnalyzer
    {
        private string _textToAnalyze;

        public TextAnalyzer(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new ArgumentException("Tekst nie może być pusty.");

            _textToAnalyze = text;
        }
        // liczenie słów
        public int CountWords()
        {
            return _textToAnalyze.Split(new char[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }
        // Liczenie znaków
        public int CountCharacters(bool includeSpaces = true)
        {
            if (includeSpaces)
                return _textToAnalyze.Length;

            return _textToAnalyze.Replace(" ", "").Length;
        }

        // Liczenie samogłosek
        public int CountVowels()
        {
           
            char[] vowels = { 'a', 'e', 'i', 'o', 'u', 'y', 'ą', 'ę', 'ó',
                              'A', 'E', 'I', 'O', 'U', 'Y', 'Ą', 'Ę', 'Ó' };

            return _textToAnalyze.Count(c => vowels.Contains(c));
        }

        // Szukanie konkretnego słowa
        public int CountSpecificWord(string wordToFind)
        {
            if (string.IsNullOrWhiteSpace(wordToFind))
                return 0;

            char[] separators = { ' ', '\r', '\n', '\t', '.', ',', '!', '?', ';', ':' };
            var words = _textToAnalyze.Split(separators, StringSplitOptions.RemoveEmptyEntries);

          
            return words.Count(w => string.Equals(w, wordToFind, StringComparison.OrdinalIgnoreCase));
        }
    }
}