using System;

namespace EnglishLMS_DataAccess
{
    internal class clsDataAccessSettings
    {
        public static readonly string connectionString =
            @$"Data Source={Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)}\ELMS\EnglishLMS.db";
    }
}
