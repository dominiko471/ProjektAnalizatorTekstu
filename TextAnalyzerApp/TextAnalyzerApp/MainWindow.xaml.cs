using System;
using System.Windows;

namespace TextAnalyzerApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void AnalyzeButton_Click(object sender, RoutedEventArgs e)
        {
            string textFromUser = InputTextBox.Text;
            string wordToFind = SearchWordTextBox.Text;

            try
            {
                TextAnalyzer analyzer = new TextAnalyzer(textFromUser);

                int wordCount = analyzer.CountWords();
                int charCount = analyzer.CountCharacters(true);
                int charCountNoSpaces = analyzer.CountCharacters(false);
                int vowelsCount = analyzer.CountVowels();
                int specificWordCount = analyzer.CountSpecificWord(wordToFind);

                ResultTextBlock.Text = $"Liczba słów: {wordCount}\n" +
                                       $"Liczba znaków (ze spacjami): {charCount}\n" +
                                       $"Liczba znaków (bez spacji): {charCountNoSpaces}\n" +
                                       $"Liczba samogłosek: {vowelsCount}\n" +
                                       $"Wystąpienia słowa '{wordToFind}': {specificWordCount}";
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}