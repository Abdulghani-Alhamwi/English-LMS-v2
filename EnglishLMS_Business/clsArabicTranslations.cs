using EnglishLMS_DataAccess;
using Microsoft.Data.Sqlite;
using System.Data;

namespace EnglishLMS_Business
{
    public class clsArabicTranslations
    {
        public enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;

        public int? ArabicTranslationRecordID { get; set; }
        public string ArabicTranslation1 { get; set; }
        public string? ArabicTranslation2 { get; set; }
        public string? ArabicTranslation3 { get; set; }
        public string? ArabicTranslation4 { get; set; }
        public int EnglishWordID { get; set; }

        public clsArabicTranslations(string ArabicTranslation1, string? ArabicTranslation2, string? ArabicTranslation3, string? ArabicTranslation4)
        {
            this.ArabicTranslation1 = ArabicTranslation1;
            this.ArabicTranslation2 = ArabicTranslation2;
            this.ArabicTranslation3 = ArabicTranslation3;
            this.ArabicTranslation4 = ArabicTranslation4;
        }
        private bool _AddNewTranslations()
        {
            ArabicTranslationRecordID = clsArabicTranslationsData.AddNewWordTranslations(EnglishWordID, ArabicTranslation1, ArabicTranslation2
                , ArabicTranslation3, ArabicTranslation4);

            return (ArabicTranslationRecordID != null);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTranslations())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return false;
            }

            return false;
        }

        public static bool DeleteTranslations(int ArabicTranslationRecordID)
        {
            return clsArabicTranslationsData.DeleteTranslations(ArabicTranslationRecordID);
        }


        public static bool EditTranslations(int ArabicTranslationRecordID, string ArabicTranslation1, string? ArabicTranslation2
           , string? ArabicTranslation3, string? ArabicTranslation4)
        {
            return clsArabicTranslationsData.EditTranslations(ArabicTranslationRecordID, ArabicTranslation1, ArabicTranslation2, ArabicTranslation3, ArabicTranslation4);
        }

        public static DataTable? GetFilteredDataByArabicWord(string ArabicWord)
        {
            return clsArabicTranslationsData.GetFilteredDataByArabicWord(ArabicWord);
        }
    }
}
