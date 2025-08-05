namespace StudentRecordManager
{
    public class TeacherMenuHandler
    {
        private static string teacherFilePath = @"C:\Users\sugir\source\repos\csvprog\StudentRecordManager\csv files\TeacherDetails.csv";
        public static void GetTeacherLoginCredentials()
        {
            string userName, password;
            do
            {
                Console.Write("Enter user name : ");
                userName = Console.ReadLine();
            }
            while (LoginHelperFunctions.IsInputNull(userName) || !LoginHelperFunctions.IsCorrectUserName(userName));
            do
            {
                Console.Write("Enter password : ");
                password = Console.ReadLine();
            }
            while (LoginHelperFunctions.IsInputNull(password) || !LoginHelperFunctions.IsCorrectPassword(userName,password));
            DisplayFunctionalites(userName);
        }
        public static void GetTeacherCredentialsToSignIN()
        {
            string userName, password;
            do
            {
                Console.Write("Enter user name : ");
                userName = Console.ReadLine();
            }
            while (LoginHelperFunctions.IsInputNull(userName) || LoginHelperFunctions.IsNewUserName(userName));
            do
            {
                Console.Write("Enter password : ");
                password = Console.ReadLine();
            }
            while (LoginHelperFunctions.IsInputNull(password) || !LoginHelperFunctions.IsValidPassword(password));
            AddNewTeacherLoginCredentials(userName, password);
        }
        public static void AddNewTeacherLoginCredentials(string userName, string password)
        {
            string newData = $"\n{userName},{password}";
            File.AppendAllText(teacherFilePath, newData);
            CreateNewFile(userName);
        }
        public static void CreateNewFile(string userName)
        {
            string filePath = $@"C:\Users\sugir\source\repos\csvprog\StudentRecordManager\csv files\{userName}";
            if (!File.Exists(filePath))
            {
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    writer.WriteLine("Username,Password,CreatedTime"); // CSV header
                    Console.WriteLine($"New file created: {filePath}");
                }
            }
        }
        public static void DisplayFunctionalites(string userName)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== MENU ===");
                Console.WriteLine("1 - Add");
                Console.WriteLine("2 - Display");
                Console.WriteLine("3 - Edit");
                Console.WriteLine("4 - Delete");
                Console.WriteLine("0 - Exit");
                Console.Write("Enter your choice: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("You chose: Add");
                        Functionalites.AddStudentDetails(userName);
                        break;

                    case "2":
                        Console.WriteLine("You chose: Display");
                        Functionalites.DisplayDetails(userName);
                        break;

                    case "3":
                        Console.WriteLine("You chose: Edit");
                        // Call your Edit method here
                        break;

                    case "4":
                        Console.WriteLine("You chose: Delete");
                        // Call your Delete method here
                        break;

                    case "0":
                        Console.WriteLine("Exiting program...");
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please enter a number from 0 to 4.");
                        break;
                }
            }

        }
    }
}
