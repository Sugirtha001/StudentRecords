namespace StudentRecordManager
{
    public class MainMenuHandler
    {
        public static void Main()
        {
            bool isExitSelected = false;
            do
            {
                Console.WriteLine("1-Login");
                Console.WriteLine("2.-Sign up");
                Console.WriteLine("3.Exit.");
                if (int.TryParse(Console.ReadLine(), out int userChoise))
                {
                    switch (userChoise)
                    {
                        case 0:
                            isExitSelected = true;
                            break;
                        case 1:
                            TeacherMenuHandler.GetTeacherLoginCredentials();
                            break;
                        case 2:
                            TeacherMenuHandler.GetTeacherCredentialsToSignIN();
                            break;
                        default:
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\nInvalid choice");
                            Console.ResetColor();
                            break;
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nInvalid choice");
                    Console.ResetColor();
                }
            }
            while (!isExitSelected) ;
                
         }
    }
}