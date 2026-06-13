using MySql.Data.MySqlClient;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Data
{
    public class StudentRepository
    {
        public List<Student> GetAllStudents()
        {
            var students = new List<Student>();

            try
            {
                using (var connection = MySqlConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM students ORDER BY id";

                    using (var command = new MySqlCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            students.Add(new Student
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                StudentId = reader["student_id"].ToString() ?? string.Empty,
                                Name = reader["name"].ToString() ?? string.Empty,
                                Age = Convert.ToInt32(reader["age"]),
                                Grade = Convert.ToInt32(reader["grade"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving students: {ex.Message}", ex);
            }

            return students;
        }

        public Student? GetStudentById(int id)
        {
            try
            {
                using (var connection = MySqlConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM students WHERE id = @Id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new Student
                                {
                                    Id = Convert.ToInt32(reader["id"]),
                                    StudentId = reader["student_id"].ToString() ?? string.Empty,
                                    Name = reader["name"].ToString() ?? string.Empty,
                                    Age = Convert.ToInt32(reader["age"]),
                                    Grade = Convert.ToInt32(reader["grade"])
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving student: {ex.Message}", ex);
            }

            return null;
        }

        public int AddStudent(Student student)
        {
            try
            {
                using (var connection = MySqlConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    string query = "INSERT INTO students (student_id, name, age, grade) VALUES (@StudentId, @Name, @Age, @Grade)";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@StudentId", student.StudentId);
                        command.Parameters.AddWithValue("@Name", student.Name);
                        command.Parameters.AddWithValue("@Age", student.Age);
                        command.Parameters.AddWithValue("@Grade", student.Grade);

                        return command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding student: {ex.Message}", ex);
            }
        }

        public int UpdateStudent(Student student)
        {
            try
            {
                using (var connection = MySqlConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    string query = "UPDATE students SET student_id = @StudentId, name = @Name, age = @Age, grade = @Grade WHERE id = @Id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", student.Id);
                        command.Parameters.AddWithValue("@StudentId", student.StudentId);
                        command.Parameters.AddWithValue("@Name", student.Name);
                        command.Parameters.AddWithValue("@Age", student.Age);
                        command.Parameters.AddWithValue("@Grade", student.Grade);

                        return command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error updating student: {ex.Message}", ex);
            }
        }

        public int DeleteStudent(int id)
        {
            try
            {
                using (var connection = MySqlConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    string query = "DELETE FROM students WHERE id = @Id";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);

                        return command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting student: {ex.Message}", ex);
            }
        }

        public int GetStudentCount()
        {
            try
            {
                using (var connection = MySqlConnectionFactory.CreateConnection())
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM students";

                    using (var command = new MySqlCommand(query, connection))
                    {
                        return Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting student count: {ex.Message}", ex);
            }
        }
    }
}
