namespace APILAB12.Response
{
    public class EnrollmentResponseV1
    {
        public int EnrollmentId { get; set; }

        public int StudentId { get; set; }
        public string StudentName { get; set; }

        public int CourseId { get; set; }
        public string CourseName { get; set; }

        public DateTime EnrollmentDate { get; set; }
        public string Status { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
