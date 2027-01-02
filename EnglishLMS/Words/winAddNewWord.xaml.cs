using EnglishLMS_Business;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace EnglishLMS
{
    public partial class winAddNewWord : Window
    {
        private clsEnglishWord _NewEnglishWord;

        private Brush _btnAddNewWordBackground;
        public event EventHandler<AddedWordEventArgs> OnAddedWord;

        public winAddNewWord()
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
            //if (txtArabicTranslation1.Text.Trim() == "" || txtEnglishWord.Text.Trim() == "")
            //{
            //    MessageBox.Show("You must enter english word and one arabic translation at least!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            //    return;
            //}

            //_NewEnglishWord = new clsEnglishWord(txtEnglishWord.Text.Trim(), txtArabicTranslation1.Text.Trim(), txtArabicTranslation2.Text.Trim(), txtArabicTranslation3.Text.Trim(), txtArabicTranslation4.Text.Trim());
            //_NewEnglishWord.AddedWord += OnAddedWord;

            List<clsEnglishWord> EnglishWords = new List<clsEnglishWord>();

            clsEnglishWord _NewEnglishWord;

            // 1
            _NewEnglishWord = new clsEnglishWord(
                "Convenient factory methods",
                "دوال إنشاء ملائمة",
                "دوال إنشاء سهلة الاستخدام",
                null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 2
            _NewEnglishWord = new clsEnglishWord(
                "Continuations",
                "مهام المتابعة",
                null, null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 3
            _NewEnglishWord = new clsEnglishWord(
                "Task continuations",
                "مهام المتابعة",
                null, null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 4
            _NewEnglishWord = new clsEnglishWord(
                "Fine-grained control",
                "تحكّم دقيق ومفصّل",
                "تحكّم دقيق في كيفية جدولة المهام وتنفيذها وتحديد سلوكها",
                null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 5
            _NewEnglishWord = new clsEnglishWord(
                "Fine-grained",
                "دقيق التجزئة",
                "ذو مستوى تجزئة دقيق",
                null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 6
            _NewEnglishWord = new clsEnglishWord(
                "Fairness",
                "العدالة",
                "الإنصاف",
                "العدالة في جدولة المهام",
                null);
            EnglishWords.Add(_NewEnglishWord);

            // 7
            _NewEnglishWord = new clsEnglishWord(
                "Hints to",
                "يعطي تلميحًا إلى",
                "يوجّه",
                null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 8
            _NewEnglishWord = new clsEnglishWord(
                "Coarse-grained operation",
                "عملية ذات مستوى تجزئة خشن",
                "عملية طويلة التنفيذ وذات مستوى تجزئة خشن",
                null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 9
            _NewEnglishWord = new clsEnglishWord(
                "Coarse-grained",
                "خشن التجزئة",
                "ذو مستوى تجزئة خشن",
                null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 10
            _NewEnglishWord = new clsEnglishWord(
                "Ambient",
                "المحيط",
                "الساري في السياق الحالي",
                null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 11
            _NewEnglishWord = new clsEnglishWord(
                "Ambient task",
                "المهمة المحيطة",
                null, null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 12
            _NewEnglishWord = new clsEnglishWord(
                "Ambient task scheduler",
                "مجدول المهام الساري في سياق التنفيذ الحالي",
                null, null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 13
            _NewEnglishWord = new clsEnglishWord(
                "Run Continuations Asynchronously",
                "جدولة مهام المتابعة لتنفيذها بصورة غير متزامنة",
                null, null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 14
            _NewEnglishWord = new clsEnglishWord(
                "In relation to",
                "بالنسبة إلى",
                "فيما يتعلق بـ",
                null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 15
            _NewEnglishWord = new clsEnglishWord(
                "Fair manner",
                "بطريقة عادلة",
                "بطريقة تراعي العدالة في الجدولة مقارنةً بالمهام الأخرى",
                null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 16
            _NewEnglishWord = new clsEnglishWord(
                "Advantageous",
                "مفيد",
                "ذو فائدة",
                null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 17
            _NewEnglishWord = new clsEnglishWord(
                "Nested task structure",
                "بنية المهام المتداخلة",
                "بنية تتضمن مهامًا فرعية مرتبطة بالمهمة الأم",
                null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 18
            _NewEnglishWord = new clsEnglishWord(
                "Antecedent",
                "سابق",
                null, null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 19
            _NewEnglishWord = new clsEnglishWord(
                "Antecedent task",
                "المهمة السابقة",
                null, null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 20
            _NewEnglishWord = new clsEnglishWord(
                "LazyCancellation",
                "الإلغاء المؤجّل",
                null, null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 21
            _NewEnglishWord = new clsEnglishWord(
                "Cancellation token",
                "رمز الإلغاء",
                null, null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 22
            _NewEnglishWord = new clsEnglishWord(
                "NotOnRanToCompletion",
                "عدم التنفيذ عند اكتمال المهمة السابقة بنجاح",
                null, null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 23
            _NewEnglishWord = new clsEnglishWord(
                "Faulted",
                "في حالة فشل",
                null, null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 24
            _NewEnglishWord = new clsEnglishWord(
                "NotOnFaulted",
                "عدم التنفيذ عند فشل المهمة السابقة",
                null, null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 25
            _NewEnglishWord = new clsEnglishWord(
                "Throughput",
                "معدّل الإنجاز",
                "الإنتاجية",
                "معدّل إنجاز المهام خلال فترة زمنية معينة",
                null);
            EnglishWords.Add(_NewEnglishWord);

            // 26
            _NewEnglishWord = new clsEnglishWord(
                "Concurrency limits",
                "حدود التزامن",
                null, null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 27
            _NewEnglishWord = new clsEnglishWord(
                "Synchronization Context Integration",
                "التكامل مع سياق المزامنة",
                null, null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 28
            _NewEnglishWord = new clsEnglishWord(
                "Task Factory",
                "مصنع المهام",
                null, null, null);
            EnglishWords.Add(_NewEnglishWord);

            // 29
            _NewEnglishWord = new clsEnglishWord(
                "TaskFactory class",
                "فئة مصنع المهام",
                null, null, null);
            EnglishWords.Add(_NewEnglishWord);

            for (int i = 0; i < EnglishWords.Count; i++)
            {
                if (!EnglishWords[i].Save())
                    MessageBox.Show("Saving Failed", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

            }
            MessageBox.Show("Saved Successfully", "Succeeded", MessageBoxButton.OK, MessageBoxImage.Information);
            this.Close();
           // if (_NewEnglishWord.Save())
            //{
            //    MessageBox.Show("Saved Successfully", "Succeeded", MessageBoxButton.OK, MessageBoxImage.Information);
            //    this.Close();
            //}

            //else
            //    MessageBox.Show("Saving Failed", "Error", MessageBoxButton.OK, MessageBoxImage.Error);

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