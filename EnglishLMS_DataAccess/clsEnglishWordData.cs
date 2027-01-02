using EnglishLMS_DataAccess;
using Microsoft.Data.Sqlite;
using System.Data;

namespace clsEnglishLMS_DataAccess
{
    public class clsEnglishWordData
    {
        public static DataTable? GetEnglishWordsWithTranslations(byte WantedNumberOfRecords, int? LastBroughtWordID = null)
        {
            DataTable? dtEnglishWords = null;

            string query;

            if (LastBroughtWordID == null)
                query = $@"SELECT EnglishWords.EnglishWordID, EnglishWordsTranslations.ArabicTranslationRecordID, EnglishWords.EnglishWord, EnglishWordsTranslations.Translation1, EnglishWordsTranslations.Translation2
                       , EnglishWordsTranslations.Translation3, EnglishWordsTranslations.Translation4
                       FROM EnglishWords INNER JOIN EnglishWordsTranslations ON EnglishWords.EnglishWordID = EnglishWordsTranslations.EnglishWordID ORDER BY EnglishWords.EnglishWordID DESC LIMIT {WantedNumberOfRecords}";

            else
                query = $@"SELECT EnglishWords.EnglishWordID, EnglishWordsTranslations.ArabicTranslationRecordID, EnglishWords.EnglishWord, EnglishWordsTranslations.Translation1, EnglishWordsTranslations.Translation2
                          , EnglishWordsTranslations.Translation3, EnglishWordsTranslations.Translation4
                          FROM EnglishWords INNER JOIN EnglishWordsTranslations ON EnglishWords.EnglishWordID = EnglishWordsTranslations.EnglishWordID
                          WHERE EnglishWords.EnglishWordID < {LastBroughtWordID} ORDER BY EnglishWords.EnglishWordID DESC LIMIT {WantedNumberOfRecords}";


            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.connectionString))
            {
                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using (SqliteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dtEnglishWords = new DataTable();
                                dtEnglishWords.Load(reader);
                            }
                        }
                    }

                    catch { }

                }
            }

            return dtEnglishWords;
        }

        public static DataTable? GetAllEnglishWordsWithTranslations()
        {
            DataTable? dtEnglishWords = null;

            string query = $@"SELECT EnglishWords.EnglishWordID, EnglishWordsTranslations.ArabicTranslationRecordID, EnglishWords.EnglishWord, EnglishWordsTranslations.Translation1, EnglishWordsTranslations.Translation2
                       , EnglishWordsTranslations.Translation3, EnglishWordsTranslations.Translation4
                       FROM EnglishWords INNER JOIN EnglishWordsTranslations ON EnglishWords.EnglishWordID = EnglishWordsTranslations.EnglishWordID ORDER BY EnglishWords.EnglishWordID DESC";

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.connectionString))
            {
                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using (SqliteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dtEnglishWords = new DataTable();
                                dtEnglishWords.Load(reader);
                            }
                        }
                    }

                    catch { }

                }
            }

            return dtEnglishWords;
        }

        public static int? AddNewWord(string EnglishWord)
        {

            string query = @"INSERT INTO EnglishWords (EnglishWord,IsStudied,IsDelayedForStudy) VALUES (@EnglishWord,0,0);
                             SELECT LAST_INSERT_ROWID()";

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.connectionString))
            {
                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EnglishWord", EnglishWord);

                    try
                    {
                        connection.Open();
                        object? result = command.ExecuteScalar();

                        if (result != null)
                            return Convert.ToInt32(result);
                    }

                    catch { }

                }
            }

            return null;
        }

        public static bool DeleteWord(int EnglishWordID)
        {
            byte AffectedRows = 0;

            string query = @"DELETE FROM EnglishWords WHERE EnglishWordID = @EnglishWordID";

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.connectionString))
            {
                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EnglishWordID", EnglishWordID);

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

        public static bool EditWord(int EnglishWordID, string EnglishWord, bool IsStudied, bool IsDelayedForStudy)
        {
            byte AffectedRows = 0;

            string query = @"UPDATE EnglishWords SET EnglishWord = @EnglishWord, IsStudied = @IsStudied,
                             IsDelayedForStudy = @IsDelayedForStudy WHERE EnglishWordID = @EnglishWordID";

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.connectionString))
            {
                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EnglishWordID", EnglishWordID);
                    command.Parameters.AddWithValue("@EnglishWord", EnglishWord);
                    command.Parameters.AddWithValue("@IsStudied", IsStudied);
                    command.Parameters.AddWithValue("@IsDelayedForStudy", IsDelayedForStudy);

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


        public static bool MarkWordAsStudied(int EnglishWordID)
        {
            byte AffectedRows = 0;

            string query = @"UPDATE EnglishWords SET IsStudied = 1, IsDelayedForStudy = 0 WHERE EnglishWordID = @EnglishWordID";

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.connectionString))
            {
                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EnglishWordID", EnglishWordID);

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

        public static bool DelayWordToStudyLater(int EnglishWordID)
        {
            byte AffectedRows = 0;

            string query = @"UPDATE EnglishWords SET IsDelayedForStudy = 1, IsStudied = 0 WHERE EnglishWordID = @EnglishWordID";

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.connectionString))
            {
                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EnglishWordID", EnglishWordID);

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

        public static bool IsMarkedWordAsStudied(int EnglishWordID)
        {
            string query = @"SELECT IsStudied FROM EnglishWords WHERE EnglishWordID = @EnglishWordID";

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.connectionString))
            {
                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EnglishWordID", EnglishWordID);

                    try
                    {
                        connection.Open();
                        object? result = command.ExecuteScalar();

                        if (result != null)
                            return Convert.ToBoolean(result);
                    }

                    catch { }

                    return false;
                }
            }
        }

        public static bool IsDelayedWordToBeStudied(int EnglishWordID)
        {
            string query = @"SELECT IsDelayedForStudy FROM EnglishWords WHERE EnglishWordID = @EnglishWordID";

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.connectionString))
            {
                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EnglishWordID", EnglishWordID);

                    try
                    {
                        connection.Open();
                        object? result = command.ExecuteScalar();

                        if (result != null)
                            return Convert.ToBoolean(result);
                    }

                    catch { }

                    return false;
                }
            }
        }

        public static DataTable? GetFilteredDataByEnglishWord(string EnglishWord)
        {
            if (string.IsNullOrEmpty(EnglishWord?.Trim()))
                return null;

            string query = @"SELECT EnglishWords.EnglishWordID, EnglishWordsTranslations.ArabicTranslationRecordID, EnglishWords.EnglishWord, EnglishWordsTranslations.Translation1, EnglishWordsTranslations.Translation2
                           , EnglishWordsTranslations.Translation3, EnglishWordsTranslations.Translation4
                             FROM EnglishWords INNER JOIN EnglishWordsTranslations ON EnglishWords.EnglishWordID = EnglishWordsTranslations.EnglishWordID
                             WHERE EnglishWords.EnglishWord LIKE @EnglishWord || '%' ORDER BY EnglishWords.EnglishWordID DESC";

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.connectionString))
            {
                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@EnglishWord", EnglishWord);

                    try
                    {
                        connection.Open();

                        using (SqliteDataReader reader = command.ExecuteReader())
                        {
                            if(reader.HasRows)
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

        public static int? GetTotalWordsCount()
        {
            string query = @"SELECT Count(EnglishWordID) FROM EnglishWords";

            using (SqliteConnection connection = new SqliteConnection(clsDataAccessSettings.connectionString))
            {
                using (SqliteCommand command = new SqliteCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        object? result = command.ExecuteScalar();

                        if (result != null)
                            return Convert.ToInt32(result);
                    }

                    catch { }

                    return null;
                }
            }
        }
    }
}