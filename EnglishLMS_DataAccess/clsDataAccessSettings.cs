using System;

namespace EnglishLMS_DataAccess
{
    public class clsDataAccessSettings
    {
        public static string connectionString { get; set; } =
            @$"Data Source={Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)}\ELMS\EnglishLMS.db";
    }
}
