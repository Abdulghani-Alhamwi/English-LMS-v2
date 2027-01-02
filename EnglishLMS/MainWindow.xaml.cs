using EnglishLMS.Utility;
using EnglishLMS_Business;
using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace EnglishLMS
{
    public partial class MainWindow : Window
    {
        private string _EnglishWordFilterDefaultText = "Search For An English Word";
        private string _ArabicWordFilterDefaultText = "Search By An Arabic Translation";
        private bool _Mute { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            this.WindowState = WindowState.Minimized;
        }

        private void _SetDataGridStyle()
        {
            Style headerStyle = new Style(typeof(DataGridColumnHeader));

            headerStyle.Setters.Add(new Setter(DataGridColumnHeader.BackgroundProperty, new SolidColorBrush(Color.FromRgb(30, 30, 30))));
            headerStyle.Setters.Add(new Setter(DataGridColumnHeader.ForegroundProperty, new SolidColorBrush(Color.FromRgb(245, 245, 245))));
            headerStyle.Setters.Add(new Setter(DataGridColumnHeader.FontWeightProperty, FontWeights.Bold));
            headerStyle.Setters.Add(new Setter(DataGridColumnHeader.PaddingProperty, new Thickness(20, 10, 20, 10)));

            dgEnglishWordsAndTranslations.ColumnHeaderStyle = headerStyle;
        }

        private void _SetDataGridColumnsLayout()
        {
            if (dgEnglishWordsAndTranslations.Items.Count == 0)
                return;

            dgEnglishWordsAndTranslations.Columns[0].Header = "E.ID";
            dgEnglishWordsAndTranslations.Columns[1].Header = "A.ID";
            dgEnglishWordsAndTranslations.Columns[2].Header = "English Word";
            dgEnglishWordsAndTranslations.Columns[3].Header = "Translation 1";
            dgEnglishWordsAndTranslations.Columns[4].Header = "Translation 2";
            dgEnglishWordsAndTranslations.Columns[5].Header = "Translation 3";
            dgEnglishWordsAndTranslations.Columns[6].Header = "Translation 4";

            dgEnglishWordsAndTranslations.Columns[0].Width = 130;
            dgEnglishWordsAndTranslations.Columns[1].Width = 130;
            dgEnglishWordsAndTranslations.Columns[2].Width = 500;
            dgEnglishWordsAndTranslations.Columns[3].Width = 500;
            dgEnglishWordsAndTranslations.Columns[4].Width = 500;
            dgEnglishWordsAndTranslations.Columns[5].Width = 500;
            dgEnglishWordsAndTranslations.Columns[6].Width = 500;
        }

        bool _IsChangedDefaultSpeaker;

        private void winMainScreen_Loaded(object? sender, RoutedEventArgs? e)
        {
            clsUtil.AddResponsivenessToFitAnyDisplayScale(this,grid);

            string DatabaseDirectoryName = @$"{Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)}\ELMS";
            if (!Directory.Exists(DatabaseDirectoryName))
            {
                Directory.CreateDirectory(DatabaseDirectoryName);
            }

            string DatabaseCurrentPath = AppDomain.CurrentDomain.BaseDirectory + "\\EnglishLMS.db";

            if (!File.Exists(DatabaseDirectoryName + "\\EnglishLMS.db"))
                File.Copy(DatabaseCurrentPath, DatabaseDirectoryName + "\\EnglishLMS.db", true);

            dgEnglishWordsAndTranslations.ItemsSource = clsEnglishWord.GetEnglishWordsWithTranslations(clsGlobalSettings.WantedNumberOfDatabaseRecords)?.DefaultView;

            if (dgEnglishWordsAndTranslations.ItemsSource == null)
            {
                lblWordsNotFound.Visibility = Visibility.Visible;
                return;
            }
            else
                lblWordsNotFound.Visibility = Visibility.Hidden;

            int? TotalWords = clsEnglishWord.GetTotalWordsCount();

            if (TotalWords == 1)
                lblTotalNumberOfWords.Content = "Total Number Of Words : 1 Word";

            else
                lblTotalNumberOfWords.Content = "Total Number Of Words : "+TotalWords+ " Words";

            _SetDataGridStyle();
            _SetDataGridColumnsLayout();

            if(!_IsChangedDefaultSpeaker)
            clsSpeechManagement.ChangeSpellVoiceUsingLegacyProvider(clsSpeechManagement.enLagacySpeakersNames.MicrosoftZiraDesktop);
        }

        private void AddNewWordToDG(object sender,AddedWordEventArgs e)
        {
            DataView DataSource = (DataView)dgEnglishWordsAndTranslations.ItemsSource;
            object[] NewValues = new object[] {e.EnglishWordID,e.ArabicTranslationRecordID, e.EnglishWord, e.ArabicTranslation1, e.ArabicTranslation2, e.ArabicTranslation3, e.ArabicTranslation4 };
            DataSource?.Table?.Rows.Add(NewValues);
            DataSource?.Table?.AcceptChanges();
            DataSource?.Table?.DefaultView.Sort = $"EnglishWordID DESC";

            if(txtFilterByEnglishWord.Text != _EnglishWordFilterDefaultText)
            txtFilterByEnglishWord.Text = "";

            else if(txtFilterByArabicWord.Text != _ArabicWordFilterDefaultText)
            txtFilterByArabicWord.Text = "";

            winMainScreen_Loaded(null, null);
        }

        private void tsmiAddNew_Click(object sender, RoutedEventArgs e)
        {
            winAddNewWord window = new winAddNewWord();
            window.OnAddedWord += AddNewWordToDG;

            window.ShowDialog();
        }

        private void tsmiMarkAsStudied_Click(object sender, RoutedEventArgs e)
        {
            int EnglishWordID;

            short SelectedRows = Convert.ToInt16(dgEnglishWordsAndTranslations.SelectedItems.Count);
            for (short i = 0; i < SelectedRows; i++)
            {
                if (dgEnglishWordsAndTranslations.SelectedItems[i].GetType() != typeof(DataRowView))
                {
                    dgEnglishWordsAndTranslations.UnselectAll();
                    return;
                }

                EnglishWordID = Convert.ToInt32(((DataRowView)dgEnglishWordsAndTranslations.SelectedItems[i]).Row["EnglishWordID"]);

                if (clsEnglishWord.MarkWordAsStudied(EnglishWordID))
                {
                    DataRowView SelectedRowView = ((DataRowView)dgEnglishWordsAndTranslations.SelectedItems[i]);
                    DataGridRow? SelectedRow = dgEnglishWordsAndTranslations.ItemContainerGenerator.ContainerFromItem(SelectedRowView) as DataGridRow;

                    SelectedRow?.Background = Brushes.DarkGreen;
                }

                else
                    MessageBox.Show("Failed To Mark Word As Studied", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            dgEnglishWordsAndTranslations.UnselectAll();
        }

        private void tsmiDelayToStudyLater_Click(object sender, RoutedEventArgs e)
        {
            int EnglishWordID;
            short SelectedRows = Convert.ToInt16(dgEnglishWordsAndTranslations.SelectedItems.Count);
            for (short i = 0; i < SelectedRows; i++)
            {
                if (dgEnglishWordsAndTranslations.SelectedItems[i].GetType() != typeof(DataRowView))
                {
                    dgEnglishWordsAndTranslations.UnselectAll();
                    return;
                }

                EnglishWordID = Convert.ToInt32(((DataRowView)dgEnglishWordsAndTranslations.SelectedItems[i]).Row["EnglishWordID"]);

                if (clsEnglishWord.DelayWordToStudyLater(EnglishWordID))
                {
                    DataRowView SelectedRowView = ((DataRowView)dgEnglishWordsAndTranslations.SelectedItems[i]);
                    DataGridRow? SelectedRow = dgEnglishWordsAndTranslations.ItemContainerGenerator.ContainerFromItem(SelectedRowView) as DataGridRow;

                    SelectedRow?.Background = Brushes.DarkRed;
                }

                else
                    MessageBox.Show("Failed To Delay Word To Study Later!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            dgEnglishWordsAndTranslations.UnselectAll();
        }

        private void miDavidSpeakerVoice_Click(object sender, RoutedEventArgs e)
        {
            if (!miZiraVoice.IsChecked)
                return;

            miZiraVoice.IsChecked = false;
            clsSpeechManagement.ChangeSpellVoiceUsingLegacyProvider(clsSpeechManagement.enLagacySpeakersNames.MicrosoftDavidDesktop);
            _IsChangedDefaultSpeaker = true;
        }

        private void miZiraSpeakerVoice_Click(object sender, RoutedEventArgs e)
        {
            if (!miDavidVoice.IsChecked)
                return;

            miDavidVoice.IsChecked = false;
            clsSpeechManagement.ChangeSpellVoiceUsingLegacyProvider(clsSpeechManagement.enLagacySpeakersNames.MicrosoftZiraDesktop);
        }

        private void tsmiDeleteWord_Click(object sender, RoutedEventArgs? e)
        {
            if (dgEnglishWordsAndTranslations.Items.Count == 0)
                return;

            if (dgEnglishWordsAndTranslations.SelectedItems.Count > 3)
            {
                MessageBox.Show("You can delete only 3 words maximum at the one time!", "Information", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete?", "Question", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
                return;

            bool IsDeleted = false;
            int EnglishWordID;
            int ArabicTranslationsRecordID;

            for (byte i = 0; i < dgEnglishWordsAndTranslations.SelectedItems.Count; i++)
            {
                EnglishWordID = Convert.ToInt32(((DataRowView)dgEnglishWordsAndTranslations.SelectedItems[i]).Row["EnglishWordID"]);
                ArabicTranslationsRecordID = Convert.ToInt32(((DataRowView)dgEnglishWordsAndTranslations.SelectedItems[i]).Row["ArabicTranslationRecordID"]);

                if (clsArabicTranslations.DeleteTranslations(ArabicTranslationsRecordID))
                {
                    if (clsEnglishWord.DeleteWord(EnglishWordID))
                    {
                        IsDeleted = true;
                    }

                    else
                    {
                        IsDeleted = false;
                        MessageBox.Show($"Failed To Delete English word that has ID :{EnglishWordID} ", "Succeeded", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
                
                else
                {
                    IsDeleted = false;
                    MessageBox.Show($"Failed To Delete translations with the ID :{ArabicTranslationsRecordID} ", "Succeeded", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }

            if (IsDeleted)
                MessageBox.Show("Deleted Successfully", "Succeeded", MessageBoxButton.OK, MessageBoxImage.Information);

            winMainScreen_Loaded(null, null);
        }

        private void winMainScreen_ContentRendered(object sender, EventArgs e)
        {
            this.WindowState = WindowState.Maximized;
        }

        private void dgEnglishWordsAndTranslations_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            if (e.EditAction != DataGridEditAction.Commit)
                return;

            if (e.Column.DisplayIndex == 0 || e.Column.DisplayIndex == 1)
            {
                MessageBox.Show("You Cannot Modify Word ID Or Translation Record ID !", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                dgEnglishWordsAndTranslations.CancelEdit();
                return;
            }

            string NewValue = ((TextBox)e.EditingElement).Text;

            int EnglishWordID = Convert.ToInt32(((DataRowView)e.Row.Item)["EnglishWordID"]);
            int ArabicTranslationID = Convert.ToInt32(((DataRowView)e.Row.Item)["ArabicTranslationRecordID"]);

            string EnglishWord;
            string ArabicTranslation1;
            string? ArabicTranslation2;
            string? ArabicTranslation3;
            string? ArabicTranslation4;

            if (e.Column.DisplayIndex == 2)
                EnglishWord = NewValue;
            else
                EnglishWord = ((DataRowView)e.Row.Item)["EnglishWord"].ToString();

            if (e.Column.DisplayIndex == 3)
                ArabicTranslation1 = NewValue;
            else
                ArabicTranslation1 = ((DataRowView)e.Row.Item)["Translation1"].ToString();

            if (e.Column.DisplayIndex == 4)
                ArabicTranslation2 = NewValue;
            else

            ArabicTranslation2 = ((DataRowView)e.Row.Item)["Translation2"]?.ToString();

            if (e.Column.DisplayIndex == 5)
                ArabicTranslation3 = NewValue;
            else

                ArabicTranslation3 = ((DataRowView)e.Row.Item)["Translation3"]?.ToString();

            if (e.Column.DisplayIndex == 6)
                ArabicTranslation4 = NewValue;
            else
                ArabicTranslation4 = ((DataRowView)e.Row.Item)["Translation4"]?.ToString();


            if (clsArabicTranslations.EditTranslations(ArabicTranslationID, ArabicTranslation1, ArabicTranslation2, ArabicTranslation3, ArabicTranslation4))
            {
                bool IsEnglishWordEdited = false;
                if (clsEnglishWord.IsMarkedWordAsStudied(EnglishWordID))
                {
                    if (clsEnglishWord.EditWord(EnglishWordID, EnglishWord, true, false))
                        IsEnglishWordEdited = true;
                 }
                else if (clsEnglishWord.IsDelayedWordToBeStudied(EnglishWordID))
                {
                    if (clsEnglishWord.EditWord(EnglishWordID, EnglishWord, false,true))
                        IsEnglishWordEdited = true;
                }
                else
                {
                    if (clsEnglishWord.EditWord(EnglishWordID, EnglishWord, false, false))
                        IsEnglishWordEdited = true;
                }

                if(!IsEnglishWordEdited)
                    MessageBox.Show("Failed To Edit English Word", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                MessageBox.Show("Failed To Edit Translations", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void dgEnglishWordsAndTranslations_PreviewMouseLeftButtonUp(object sender, MouseEventArgs e)
        {
            if (_Mute)
                return;

            DataGridCell Cell = (DataGridCell)sender;

            if (Cell.IsEditing)
                return;

            if (Cell.Column.DisplayIndex != 2)
                return;

            object Row = Cell.DataContext;
            TextBlock CellText = (TextBlock)dgEnglishWordsAndTranslations.Columns[2].GetCellContent(Row);

            string FirstColumnValue = CellText?.Text;

            clsSpeechManagement.SpeakWordUsingLegacyProvider(FirstColumnValue);
        }

        private void dgEnglishWordsAndTranslations_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (e.Delta > 0)// Scrolling Up
            {
                return;
            }

            // To not bring other results than the filtered data.
            if ((txtFilterByEnglishWord.Text.Trim() != _EnglishWordFilterDefaultText && txtFilterByEnglishWord.Text.Trim() != "") || (txtFilterByArabicWord.Text.Trim() != _ArabicWordFilterDefaultText && txtFilterByArabicWord.Text.Trim() != ""))
                return;

            for (int i = 0; i < dgEnglishWordsAndTranslations.Items.Count; i++)
            {
                if (dgEnglishWordsAndTranslations.Items[dgEnglishWordsAndTranslations.Items.Count - 1].GetType() != typeof(DataRowView))
                    break;

                DataRowView RowView = ((DataRowView)dgEnglishWordsAndTranslations.Items[dgEnglishWordsAndTranslations.Items.Count - 1]);
                DataGridRow? Row = dgEnglishWordsAndTranslations.ItemContainerGenerator.ContainerFromItem(RowView) as DataGridRow;

                if (Row == null)
                    break;

                int EnglishWordID = Convert.ToInt32(RowView["EnglishWordID"]);

                if (clsEnglishWord.IsMarkedWordAsStudied(EnglishWordID))
                {
                    Row.Background = Brushes.DarkGreen;
                }

                else if (clsEnglishWord.IsDelayedWordToBeStudied(EnglishWordID))
                {
                    Row.Background = Brushes.DarkRed;
                }
            }

            object LastItem = dgEnglishWordsAndTranslations.Items[dgEnglishWordsAndTranslations.Items.Count - 1];

            TextBlock cellContent = dgEnglishWordsAndTranslations.Columns[0].GetCellContent(LastItem) as TextBlock;
            if (cellContent != null)
            {
                int LastBroughtEnglishWordID = Convert.ToInt32(cellContent.Text);
                DataTable? DataTable = clsEnglishWord.GetEnglishWordsWithTranslations(clsGlobalSettings.WantedNumberOfDatabaseRecords, LastBroughtEnglishWordID);

                if (DataTable != null)
                {
                    object[] NewRow;
                    foreach (DataRow row in DataTable.Rows)
                    {
                        NewRow = new object[] { row[0], row[1], row[2], row[3], row[4], row[5], row[6] };
                        DataView DataSource = (DataView)dgEnglishWordsAndTranslations.ItemsSource;
                        DataSource.AllowNew = true;
                        DataSource.Table.Rows.Add(NewRow);
                    }
                }
            }
        }

        private void dgEnglishWordsAndTranslations_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if(e.Key == Key.Delete)
            tsmiDeleteWord_Click(sender, null);
        }

        /// <summary>
        /// // This event is fired when the row is about tio be visible in the UI
        /// </summary>
        private void dgEnglishWordsAndTranslations_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.Item.GetType() != typeof(DataRowView))
                return;

            DataRowView Item = (DataRowView)e.Row.Item;

            int EnglishWordID = Convert.ToInt32(Item["EnglishWordID"]);

            if (clsEnglishWord.IsMarkedWordAsStudied(EnglishWordID))
            {
                e.Row.Background = Brushes.DarkGreen;
            }

            else if (clsEnglishWord.IsDelayedWordToBeStudied(EnglishWordID))
            {
                e.Row.Background = Brushes.DarkRed;
            }

            else
                e.Row.Background = dgEnglishWordsAndTranslations.Background;
        }


        private void txtFilter_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (((TextBox)sender).Text.Trim() == _EnglishWordFilterDefaultText || ((TextBox)sender).Text.Trim() == _ArabicWordFilterDefaultText)
                return;

            if (((TextBox)sender).Text.Trim() == "")
            {
                lblWordsNotFound.Visibility = Visibility.Hidden;
                dgEnglishWordsAndTranslations.ItemsSource = clsEnglishWord.GetEnglishWordsWithTranslations(clsGlobalSettings.WantedNumberOfDatabaseRecords)?.DefaultView;
            }

            else
            {
                if (((TextBox)sender).Tag.ToString() == "E")
                    dgEnglishWordsAndTranslations.ItemsSource = clsEnglishWord.GetFilteredDataByEnglishWord(((TextBox)sender).Text.Trim())?.DefaultView;

                else
                    dgEnglishWordsAndTranslations.ItemsSource = clsArabicTranslations.GetFilteredDataByArabicWord(((TextBox)sender).Text.Trim())?.DefaultView;

                if (dgEnglishWordsAndTranslations.ItemsSource == null)
                    lblWordsNotFound.Visibility = Visibility.Visible;

                else
                    lblWordsNotFound.Visibility = Visibility.Hidden;
            }

            if (dgEnglishWordsAndTranslations.ItemsSource != null)
            {
                _SetDataGridStyle();
                _SetDataGridColumnsLayout();
            }
        }

        private void txtFilter_LostFocus(object sender, RoutedEventArgs e)
        {
            if (((TextBox)sender).Text.Trim() == "")
            {
                if (((TextBox)sender).Tag.ToString() == "E")
                    ((TextBox)sender).Text = _EnglishWordFilterDefaultText;

                else
                    ((TextBox)sender).Text = _ArabicWordFilterDefaultText;
            }
        }

        private void _SetFilterTextBoxesBasedOnSender(object sender)
        {
            if (((TextBox)sender).Text.Trim() == _EnglishWordFilterDefaultText || ((TextBox)sender).Text.Trim() == _ArabicWordFilterDefaultText)
                ((TextBox)sender).Text = "";

            if (((TextBox)sender).Tag.ToString() == "E")
                txtFilterByArabicWord.Text = _ArabicWordFilterDefaultText;

            else
                txtFilterByEnglishWord.Text = _EnglishWordFilterDefaultText;
        }

        private void txtFilter_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            _SetFilterTextBoxesBasedOnSender(sender);
        }
        
        private void chkMute_Checked(object sender, RoutedEventArgs e)
        {
            _Mute = true;
        }

        private void chkMute_Unchecked(object sender, RoutedEventArgs e)
        {
            _Mute = false;
        }

        private void txtFilter_GotFocus(object sender, RoutedEventArgs e)
        {
            _SetFilterTextBoxesBasedOnSender(sender);
        }

        private void btnCopyMyNewWordsToProjectDB_Click(object sender, RoutedEventArgs e)
        {
            if (clsEnglishWord.CopyMyNewWordsToTheProjectDataBase())
                MessageBox.Show("Successfully Done", "Succeeded");

            else
                MessageBox.Show("Operation Failed", "Failed");
        }
    }
}