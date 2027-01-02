using clsEnglishLMS_DataAccess;
using EnglishLMS_DataAccess;
using Microsoft.Data.Sqlite;
using System.Data;
using static System.Net.Mime.MediaTypeNames;

namespace EnglishLMS_Business
{
    public class AddedWordEventArgs
    {
        public int EnglishWordID { get; }
        public int ArabicTranslationRecordID { get; }
        public string EnglishWord { get;}
        public string ArabicTranslation1 { get; }
        public string? ArabicTranslation2 { get; }
        public string? ArabicTranslation3 { get; }
        public string? ArabicTranslation4 { get; }

        public AddedWordEventArgs(int EnglishWordID,int ArabicTranslationRecordID, string EnglishWord, string ArabicTranslation1, string? ArabicTranslation2, string? ArabicTranslation3, string? ArabicTranslation4)
        {
            this.EnglishWordID = EnglishWordID;
            this.ArabicTranslationRecordID = ArabicTranslationRecordID;
            this.EnglishWord = EnglishWord;
            this.ArabicTranslation1 = ArabicTranslation1;
            this.ArabicTranslation2 = ArabicTranslation2;
            this.ArabicTranslation3 = ArabicTranslation3;
            this.ArabicTranslation4 = ArabicTranslation4;
        }
    }

    public class clsEnglishWord
    {
        public enum enMode { AddNew = 0, Update = 1}
        private enMode _Mode;

        public event EventHandler<AddedWordEventArgs> AddedWord;

        public int? EnglishWordID{ get; set; }
        public string EnglishWord{ get; set; }

        public clsArabicTranslations ArabicTranslations;
        public clsEnglishWord(string EnglishWord,string ArabicTranslation1,string? ArabicTranslation2,string? ArabicTranslation3,string? ArabicTranslation4)
        {
            this.EnglishWord = EnglishWord;

            ArabicTranslations = new clsArabicTranslations(ArabicTranslation1, ArabicTranslation2, ArabicTranslation3, ArabicTranslation4);
        }

        public static DataTable? GetEnglishWordsWithTranslations(byte WanterNumberOfRecords, int? LastBroughtWordID = null)
        {
            return clsEnglishWordData.GetEnglishWordsWithTranslations(WanterNumberOfRecords, LastBroughtWordID);
        }

        public static bool CopyMyNewWordsToTheProjectDataBase()
        {
            DataTable? dtAllWordsWithTranslations = clsEnglishWordData.GetAllEnglishWordsWithTranslations();

            if (dtAllWordsWithTranslations == null)
                return false;

            string MainConnectionString = clsDataAccessSettings.connectionString;
            string TempConnectionString = @$"Data Source={AppDomain.CurrentDomain.BaseDirectory}\EnglishLMS.db";

            clsDataAccessSettings.connectionString = TempConnectionString;

            foreach(DataRow row in dtAllWordsWithTranslations.Rows)
            {
                clsEnglishWord NewWord = new clsEnglishWord(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString(), row[4].ToString());
                NewWord.Save();
            }

            clsDataAccessSettings.connectionString = MainConnectionString;
            
            return true;
        }

        private bool _AddNewWord()
        {
            EnglishWordID = clsEnglishWordData.AddNewWord(EnglishWord);

            return (EnglishWordID != null);
        }

        private void RaiseOnAddedNewWord()
        {
            RaiseOnAddedNewWord(new AddedWordEventArgs(EnglishWordID ?? -1, ArabicTranslations.ArabicTranslationRecordID ?? -1, EnglishWord, ArabicTranslations.ArabicTranslation1, ArabicTranslations.ArabicTranslation2, ArabicTranslations.ArabicTranslation3
                , ArabicTranslations.ArabicTranslation4));
        }

        protected virtual void RaiseOnAddedNewWord(AddedWordEventArgs e)
        {
            AddedWord?.Invoke(this, e);
        }

        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewWord())
                    {
                        ArabicTranslations.EnglishWordID = EnglishWordID ?? -1;
                        if (ArabicTranslations.Save())
                        {
                            RaiseOnAddedNewWord();

                            _Mode = enMode.Update;
                            return true;
                        }
                        else
                            return false;
                    }
                    else
                        return false;

                case enMode.Update:
                    return false;
            }

            return false;
        }

        public static bool DeleteWord(int EnglishWordID)
        {
            return clsEnglishWordData.DeleteWord(EnglishWordID);
        }

        public static bool EditWord(int EnglishWordID, string EnglishWord, bool IsStudied, bool IsDelayedForStudy)
        {
            return clsEnglishWordData.EditWord(EnglishWordID, EnglishWord, IsStudied, IsDelayedForStudy);
        }

        public static bool MarkWordAsStudied(int EnglishWordID)
        {
            return clsEnglishWordData.MarkWordAsStudied(EnglishWordID);
        }

        public static bool DelayWordToStudyLater(int EnglishWordID)
        {
            return clsEnglishWordData.DelayWordToStudyLater(EnglishWordID);
        }

        public static bool IsMarkedWordAsStudied(int EnglishWordID)
        {
            return clsEnglishWordData.IsMarkedWordAsStudied(EnglishWordID);
        }

        public static bool IsDelayedWordToBeStudied(int EnglishWordID)
        {
            return clsEnglishWordData.IsDelayedWordToBeStudied(EnglishWordID);
        }

        public static DataTable? GetFilteredDataByEnglishWord(string EnglishWord)
        {
            return clsEnglishWordData.GetFilteredDataByEnglishWord(EnglishWord);
        }

        public static int? GetTotalWordsCount()
        {
            return clsEnglishWordData.GetTotalWordsCount();
        }
    }
}
