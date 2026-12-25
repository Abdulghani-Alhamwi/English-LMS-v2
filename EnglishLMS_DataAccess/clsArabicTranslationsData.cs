using clsEnglishLMS_DataAccess;
using Microsoft.Data.Sqlite;
using System;
using System.Data;

namespace EnglishLMS_DataAccess
{
    public class clsArabicTranslationsData
    {
        public static int? AddNewWordTranslations(int EnglishWordID, string ArabicTranslation1, string? ArabicTranslation2
           , string? ArabicTranslation3, string? ArabicTranslation4)
        {

            string query = @"INSERT INTO EnglishWordsTranslations(EnglishWordID,Translation1,Translation2,Translation3,Translation4)
                             VALUES(@EnglishWordID,@ArabicTranslation1,@ArabicTranslation2,@ArabicTranslation3,@ArabicTranslation4);
                             SELECT LAST_INSERT_ROWID();";

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.connectionString))
            {
                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EnglishWordID", EnglishWordID);
                    command.Parameters.AddWithValue("@ArabicTranslation1", ArabicTranslation1);

                    if (!String.IsNullOrEmpty(ArabicTranslation2?.Trim()))
                        command.Parameters.AddWithValue("@ArabicTranslation2", ArabicTranslation2);
                    else
                        command.Parameters.AddWithValue("@ArabicTranslation2", DBNull.Value);

                    if (!String.IsNullOrEmpty(ArabicTranslation3?.Trim()))
                        command.Parameters.AddWithValue("@ArabicTranslation3", ArabicTranslation3);
                    else
                        command.Parameters.AddWithValue("@ArabicTranslation3", DBNull.Value);

                    if (!String.IsNullOrEmpty(ArabicTranslation4?.Trim()))
                        command.Parameters.AddWithValue("@ArabicTranslation4", ArabicTranslation4);
                    else
                        command.Parameters.AddWithValue("@ArabicTranslation4", DBNull.Value);


                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null)
                            return Convert.ToInt32(result);
                    }

                    catch { }

                }
            }

            return null;
        }

        public static bool DeleteTranslations(int ArabicTranslationRecordID)
        {
            byte AffectedRows = 0;

            string query = @"DELETE FROM EnglishWordsTranslations WHERE ArabicTranslationRecordID = @ArabicTranslationRecordID";

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.connectionString))
            {
                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ArabicTranslationRecordID", ArabicTranslationRecordID);

                    try
                    {
                        connection.Open();
                        AffectedRows = Convert.ToByte(command.ExecuteNonQuery());
                    }

                    catch { }

                }
            }

            return (AffectedRows > 0);
        }

        public static bool EditTranslations(int ArabicTranslationRecordID, string ArabicTranslation1, string? ArabicTranslation2
           , string? ArabicTranslation3, string? ArabicTranslation4)
        {
            byte AffectedRows = 0;

            string query = @"UPDATE EnglishWordsTranslations SET Translation1 = @ArabicTranslation1, Translation2 = @ArabicTranslation2,
                             Translation3 = @ArabicTranslation3, Translation4 = @ArabicTranslation4 WHERE ArabicTranslationRecordID = @ArabicTranslationRecordID";

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.connectionString))
            {
                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ArabicTranslationRecordID", ArabicTranslationRecordID);
                    command.Parameters.AddWithValue("@ArabicTranslation1", ArabicTranslation1);

                    if (!String.IsNullOrEmpty(ArabicTranslation2?.Trim()))
                        command.Parameters.AddWithValue("@ArabicTranslation2", ArabicTranslation2);
                    else
                        command.Parameters.AddWithValue("@ArabicTranslation2", DBNull.Value);

                    if (!String.IsNullOrEmpty(ArabicTranslation3?.Trim()))
                        command.Parameters.AddWithValue("@ArabicTranslation3", ArabicTranslation3);
                    else
                        command.Parameters.AddWithValue("@ArabicTranslation3", DBNull.Value);

                    if (!String.IsNullOrEmpty(ArabicTranslation4?.Trim()))
                        command.Parameters.AddWithValue("@ArabicTranslation4", ArabicTranslation4);
                    else
                        command.Parameters.AddWithValue("@ArabicTranslation4", DBNull.Value);

                    try
                    {
                        connection.Open();
                        AffectedRows = Convert.ToByte(command.ExecuteNonQuery());
                    }

                    catch { }

                }
            }

            return (AffectedRows > 0);
        }

        public static DataTable? GetFilteredDataByArabicWord(string ArabicWord)
        {
            if (string.IsNullOrEmpty(ArabicWord?.Trim()))
                return null;

            string query = @"SELECT EnglishWords.EnglishWordID, EnglishWordsTranslations.ArabicTranslationRecordID, EnglishWords.EnglishWord, EnglishWordsTranslations.Translation1, EnglishWordsTranslations.Translation2
                           , EnglishWordsTranslations.Translation3, EnglishWordsTranslations.Translation4
                             FROM EnglishWords INNER JOIN EnglishWordsTranslations ON EnglishWords.EnglishWordID = EnglishWordsTranslations.EnglishWordID
                             WHERE EnglishWordsTranslations.Translation1 LIKE @ArabicWord || '%' OR EnglishWordsTranslations.Translation2 LIKE @ArabicWord || '%' OR
                             EnglishWordsTranslations.Translation3 LIKE @ArabicWord || '%' OR EnglishWordsTranslations.Translation4 LIKE @ArabicWord || '%' ORDER BY EnglishWords.EnglishWordID DESC";

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.connectionString))
            {
                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ArabicWord", ArabicWord);

                    try
                    {
                        connection.Open();

                        using (SqliteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                DataTable dtEnglishWordWithTranslations = new DataTable();
                                dtEnglishWordWithTranslations.Load(reader);

                                return dtEnglishWordWithTranslations;
                            }
                        }
                    }

                    catch { }

                    return null;
                }
            }
        }

    }
}
