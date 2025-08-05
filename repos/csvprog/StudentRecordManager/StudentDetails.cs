namespace StudentRecordManager
{
    public class StudentDetails
    {
        public StudentDetails(string studentName, string paymentStatus, double paymentAmount, DateTime paymentDate)
        {
            this.StudentName = studentName;
            this.PaymentStatus = paymentStatus;
            this.PaymentAmount = paymentAmount;
            this.PaymentDate = paymentDate;
        }
        public string StudentName { get; set; }
        public string PaymentStatus { get; set; }
        public double PaymentAmount { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
