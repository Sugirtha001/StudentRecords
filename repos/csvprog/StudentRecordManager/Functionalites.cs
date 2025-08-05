using ConsoleTables;

namespace StudentRecordManager
{
    public class Functionalites
    {
        public static void AddStudentDetails(string userName)
        {
            string filePath = $@"C:\Users\sugir\source\repos\csvprog\StudentRecordManager\csv files\{userName}.csv";
            string studentName, paymentMode;
            List<StudentDetails> students = new List<StudentDetails>();
            double paymentAmount;
            DateTime dateTime;
            Console.Write("Enter student name");
            studentName = Console.ReadLine();
            Console.Write("Enter the mode of payment");
            paymentMode = Console.ReadLine();
            Console.Write("Enter payment amount");
            if (double.TryParse(Console.ReadLine(), out paymentAmount))
            {

            }
            else
            {
                Console.WriteLine("Invalid amount enterd.");
            }
            Console.Write("Enter the date and time the last amount was paid : ");
            if (DateTime.TryParse(Console.ReadLine(), out dateTime))
            {  }
            else
            {
                Console.WriteLine("INvalid date ");
            }
            StudentDetails studentDetail = new StudentDetails(studentName, paymentMode, paymentAmount, dateTime);
            students.Add(studentDetail);
            using (StreamWriter sw = new StreamWriter(filePath, true))
            {
                foreach (var student in students)
                {
                    string newDataToBeAdded = $"{student.StudentName},{student.PaymentStatus},{student.PaymentAmount},{student.PaymentDate}";
                    sw.WriteLine(newDataToBeAdded);
                }
            }
            Console.WriteLine("Studend details added");

        }
        public static void DisplayDetails(string userName)
        {
            string filePath = $@"C:\Users\sugir\source\repos\csvprog\StudentRecordManager\csv files\{userName}.csv";
            ConsoleTable table = new ConsoleTable();
        }
    }
}
