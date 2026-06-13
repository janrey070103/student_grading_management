namespace StudentManagementSystem.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public int Grade { get; set; }

        public bool IsPassed
        {
            get { return Grade >= 75; }
        }

        public string Status
        {
            get { return IsPassed ? "PASSED" : "FAILED"; }
        }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(StudentId) &&
                   !string.IsNullOrWhiteSpace(Name) &&
                   Age > 0 &&
                   Grade >= 0 && Grade <= 100;
        }

        public override string ToString()
        {
            return $"Student ID: {StudentId}, Name: {Name}, Age: {Age}, Grade: {Grade} ({Status})";
        }
    }
}
