using System.Configuration;

namespace StudentManagementSystem.Config
{
    public static class DbConfig
    {
        public static string GetConnectionString()
        {
            return ConfigurationManager.ConnectionStrings["MySqlConnection"].ConnectionString;
        }

        public static string ConnectionString
        {
            get
            {
                return GetConnectionString();
            }
        }

        public static string AppName
        {
            get
            {
                return ConfigurationManager.AppSettings["AppName"] ?? "Student Management System";
            }
        }

        public static string Version
        {
            get
            {
                return ConfigurationManager.AppSettings["Version"] ?? "1.0.0";
            }
        }

        public const int PassingGrade = 75;
        public const int MinGrade = 0;
        public const int MaxGrade = 100;
    }
}
    