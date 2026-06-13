using StudentManagementSystem.Data;
using StudentManagementSystem.Models;
using StudentManagementSystem.Config;

namespace StudentManagementSystem.Services
{




    public class StudentService
    {
        private readonly StudentRepository _repository;

        public StudentService()
        {
            _repository = new StudentRepository();
        }








        public (bool Success, string Message) CreateStudent(string studentId, string name, int age, int grade)
        {
            var student = new Student
            {
                StudentId = studentId,
                Name = name,
                Age = age,
                Grade = grade
            };
            return AddStudent(student);
        }





        public List<Student> ListStudents()
        {
            return GetAllStudents();
        }









        public (bool Success, string Message) EditStudent(int id, string studentId, string name, int age, int grade)
        {
            var student = new Student
            {
                Id = id,
                StudentId = studentId,
                Name = name,
                Age = age,
                Grade = grade
            };
            return UpdateStudent(student);
        }






        public (bool Success, string Message) RemoveStudent(int id)
        {
            return DeleteStudent(id);
        }





        public List<Student> GetAllStudents()
        {
            return _repository.GetAllStudents();
        }






        public Student? GetStudentById(int id)
        {
            return _repository.GetStudentById(id);
        }






        public (bool Success, string Message) AddStudent(Student student)
        {

            if (!student.IsValid())
            {
                return (false, "Invalid student data. Please check all fields.");
            }

            if (student.Grade < DbConfig.MinGrade || student.Grade > DbConfig.MaxGrade)
            {
                return (false, $"Grade must be between {DbConfig.MinGrade} and {DbConfig.MaxGrade}.");
            }

            try
            {
                int rowsAffected = _repository.AddStudent(student);
                if (rowsAffected > 0)
                {
                    string status = student.IsPassed ? "PASSED" : "FAILED";
                    return (true, $"Student added successfully! Grade: {student.Grade} ({status})");
                }
                return (false, "Failed to add student.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }






        public (bool Success, string Message) UpdateStudent(Student student)
        {

            if (!student.IsValid())
            {
                return (false, "Invalid student data. Please check all fields.");
            }

            if (student.Grade < DbConfig.MinGrade || student.Grade > DbConfig.MaxGrade)
            {
                return (false, $"Grade must be between {DbConfig.MinGrade} and {DbConfig.MaxGrade}.");
            }

            try
            {
                int rowsAffected = _repository.UpdateStudent(student);
                if (rowsAffected > 0)
                {
                    string status = student.IsPassed ? "PASSED" : "FAILED";
                    return (true, $"Student updated successfully! Grade: {student.Grade} ({status})");
                }
                return (false, "No student found with the given ID.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }






        public (bool Success, string Message) DeleteStudent(int id)
        {
            try
            {
                int rowsAffected = _repository.DeleteStudent(id);
                if (rowsAffected > 0)
                {
                    return (true, "Student deleted successfully!");
                }
                return (false, "No student found with the given ID.");
            }
            catch (Exception ex)
            {
                return (false, $"Error: {ex.Message}");
            }
        }





        public int GetStudentCount()
        {
            return _repository.GetStudentCount();
        }





        public (int Passed, int Failed) GetPassFailStatistics()
        {
            var students = _repository.GetAllStudents();
            int passed = students.Count(s => s.IsPassed);
            int failed = students.Count - passed;
            return (passed, failed);
        }
    }
}
