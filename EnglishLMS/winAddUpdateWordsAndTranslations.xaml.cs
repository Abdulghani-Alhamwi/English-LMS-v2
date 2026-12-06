using EnglishLMS_Business;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace EnglishLMS
{
    public partial class winAddUpdateWordsAndTranslations : Window
    {
        private clsEnglishWord _NewEnglishWord;

        private Brush _btnAddNewWordBackground;
        public event EventHandler<AddedWordEventArgs> OnAddedWord;

        public winAddUpdateWordsAndTranslations()
        {
            InitializeComponent();

            _btnAddNewWordBackground = brAddNewWord.Background;
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            ((TextBox)sender).Text = "";
        }

        private void Border_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (txtArabicTranslation1.Text.Trim() == "" || txtEnglishWord.Text.Trim() == "")
            {
                MessageBox.Show("You must enter english word and one arabic translation at least!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            _NewEnglishWord = new clsEnglishWord(txtEnglishWord.Text.Trim(), txtArabicTranslation1.Text.Trim(), txtArabicTranslation2.Text.Trim(), txtArabicTranslation3.Text.Trim(), txtArabicTranslation4.Text.Trim());
            _NewEnglishWord.AddedWord += OnAddedWord;

            if (_NewEnglishWord.Save())
            {
                MessageBox.Show("Saved Successfully", "Succeeded", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }

            else
                MessageBox.Show("Saving Failed", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            brAddNewWord.Background = new LinearGradientBrush(Color.FromArgb(255, 120, 0, 140), Color.FromArgb(255, 15, 150, 150),
              new Point(10, 10), new Point(20, 20));
        }

        private void brAddNewWord_MouseEnter(object sender, MouseEventArgs e)
        {
            brAddNewWord.Background = new LinearGradientBrush(Color.FromArgb(255, 140, 0, 100), Color.FromArgb(255, 15, 150, 150),
              new Point(10, 10), new Point(20, 20));
        }

        private void Border_MouseLeave(object sender, MouseEventArgs e)
        {
            brAddNewWord.Background = _btnAddNewWordBackground;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            txtEnglishWord.Focus();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                Border_MouseLeftButtonUp(sender, null);
        }

        private void brAddNewWord_GotFocus(object sender, RoutedEventArgs e)
        {
            brAddNewWord.Background = new LinearGradientBrush(Color.FromArgb(255, 140, 0, 100), Color.FromArgb(255, 15, 150, 150),
                     new Point(10, 10), new Point(20, 20));
        }

        private void brAddNewWord_LostFocus(object sender, RoutedEventArgs e)
        {
            brAddNewWord.Background = _btnAddNewWordBackground;
        }
    }
}