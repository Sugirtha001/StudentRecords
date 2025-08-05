using System.Text.RegularExpressions;

namespace StudentRecordManager
{
    public class LoginHelperFunctions
    {
        private static string teacherFilePath = @"C:\Users\sugir\source\repos\csvprog\StudentRecordManager\csv files\TeacherDetails.csv"; 
        public static bool IsInputNull(string userInput)
        {
            bool isInputNull = false;
            if (string.IsNullOrEmpty(userInput) || string.IsNullOrWhiteSpace(userInput))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Input must not be blank.");
                Console.ResetColor();
                isInputNull = true;
            }
            return isInputNull;
        }
        public static bool IsUserNameStored(string userName)
        {
            bool isUserNameStored = false;
            string[] lines = File.ReadAllLines(teacherFilePath);
            foreach (string line in lines)
            {
                string[] column = line.Split(',');
                if (column[0] == userName)
                {
                    isUserNameStored = true;
                }
            }
            return isUserNameStored;
        }
        public static bool IsCorrectUserName(string userName)
        {
            bool isCorrecctUserName = IsUserNameStored(userName);
            if (!isCorrecctUserName)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nUser name dose'nt exist.");
                Console.ResetColor();
            }
            return isCorrecctUserName;
        }
        public static bool  IsNewUserName(string userName)
        {
            bool isNewUserName = IsUserNameStored(userName);
            if (isNewUserName)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nUser name dose'nt exist.");
                Console.ResetColor();
            }
            return isNewUserName;

        }
        public static bool IsCorrectPassword(string userName, string password)
        {
            bool isCorretPassword = false;
            string[] lines = File.ReadAllLines(teacherFilePath);
            foreach (string line in lines)
            {
                string[] column = line.Split(',');
                if (column[0] == userName && column[1] == password)
                {
                    isCorretPassword = true;
                }
            }
            if (!isCorretPassword)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\nIncorrect password.");
                Console.ResetColor();
            }
            return isCorretPassword;
        }
        public static bool IsValidPassword(string password)
        {
            string pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$";
            bool isValidPassword = Regex.IsMatch(password, pattern);
            if (!isValidPassword)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid password");
                Console.ResetColor();
            }
            return isValidPassword;
        }
    }
}
