using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace u24892272_INF272_Prac7.Models
{
    public class StudentRepository
    {
        private string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=Practical_7_Db;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=\"SQL Server Management Studio\";Command Timeout=0";

        public List<Student> GetAllStudents()
        {
            //Initialising a new list of student objects
            List<Student> students = new List<Student>();
            SqlConnection conn = new SqlConnection(connectionString);

            try
            {
                conn.Open(); //Opening the database connection

                //This is my SQL select query to select all student details and their grade
                string sql = "SELECT s.Student_Id, s.Name, s.Surname, s.Email, s.DateOfBirth, g.Average_Grade " +
                             "FROM Student s " +
                             "LEFT JOIN Grade g ON s.Student_Id = g.Student_Id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    //Instantiating a new student object
                    Student student = new Student();

                    //Reading all the data from the database into the student object
                    student.Student_Id = Convert.ToInt32(reader["Student_Id"]);
                    student.Name = reader["Name"].ToString();
                    student.Surname = reader["Surname"].ToString();
                    student.Email = reader["Email"].ToString();
                    student.DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                    
                    //Making sure that if the student doesn't have a grade we assign a normal C# null to prevent the program from crashing
                    if (reader["Average_Grade"] != DBNull.Value)
                    {
                        student.Grade = Convert.ToDecimal(reader["Average_Grade"]);
                    }
                    else 
                    {
                        student.Grade = null;
                    }

                    students.Add(student); //Add the newly "populated" object to the list
                }
            }
            catch(Exception ex)
            {
                //Display an error message indicating what the error is should one occur
                throw new Exception("Error retrieving students: " + ex.Message); 
            }
            finally 
            {
                conn.Close(); //Close the connection when I'm done
            }

            return students; //Return the list to the controller
        }

        public decimal GetClassAverage()
        {
            decimal classAverage = 0;
            SqlConnection conn = new SqlConnection(connectionString);

            try
            {
                conn.Open();

                //Use the SQL AVG() aggregate function on the Grade table
                string sql = "SELECT AVG(Average_Grade) FROM Grade";
                SqlCommand cmd = new SqlCommand(sql, conn);

                //ExecuteScalar is used specifically for aggregate queries returning a single value
                object result = cmd.ExecuteScalar();

                //Safely check if the database returned a valid number (in case the table is empty)
                if (result != DBNull.Value && result != null)
                {
                    classAverage = Convert.ToDecimal(result);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error calculating average: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }

            //Rounding to 2 decimal places
            return Math.Round(classAverage, 2);
        }

        public void InsertStudent(Student student)
        {
            SqlConnection conn = new SqlConnection(connectionString);

            try
            {
                conn.Open();

                //Parameterized INSERT statement targeting only the Student table
                string sql = "INSERT INTO Student (Name, Surname, Email, DateOfBirth) " +
                             "VALUES (@Name, @Surname, @Email, @DateOfBirth)";

                SqlCommand cmd = new SqlCommand(sql, conn);

                //Binding the C# model properties to the SQL parameters safely
                cmd.Parameters.AddWithValue("@Name", student.Name);
                cmd.Parameters.AddWithValue("@Surname", student.Surname);
                cmd.Parameters.AddWithValue("@Email", student.Email);
                cmd.Parameters.AddWithValue("@DateOfBirth", student.DateOfBirth);

                //Using ExecuteNonQuery because this is an INSERT command
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding student: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        //This method is used to fetch a single student to populate the Update Form
        public Student GetStudentById(int id)
        {
            Student student = new Student();
            SqlConnection conn = new SqlConnection(connectionString);

            try
            {
                conn.Open();

                string sql = "SELECT s.Student_Id, s.Name, s.Surname, s.Email, s.DateOfBirth, g.Average_Grade AS Grade " +
                             "FROM Student s " +
                             "LEFT JOIN Grade g ON s.Student_Id = g.Student_Id " +
                             "WHERE s.Student_Id = @Id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                // ExecuteReader retrieves the data returned from the SELECT query
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    student.Student_Id = Convert.ToInt32(reader["Student_Id"]);
                    student.Name = reader["Name"].ToString();
                    student.Surname = reader["Surname"].ToString();
                    student.Email = reader["Email"].ToString();
                    student.DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);

                    if (reader["Grade"] != DBNull.Value)
                    {
                        student.Grade = Convert.ToDecimal(reader["Grade"]);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving student: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return student;
        }

        public void UpdateStudentGrade(int studentId, decimal grade)
        {
            SqlConnection conn = new SqlConnection(connectionString);

            try
            {
                conn.Open();

                //Checking if a grade record already exists
                string checkSql = "SELECT COUNT(*) FROM Grade WHERE Student_Id = @Id";
                
                SqlCommand checkCmd = new SqlCommand(checkSql, conn);
                checkCmd.Parameters.AddWithValue("@Id", studentId);

                int recordCount = (int)checkCmd.ExecuteScalar();

                //Beginning the SQL to update the grade
                string saveSql = "";
                if (recordCount > 0)
                {
                    //A record exists, so we UPDATE
                    saveSql = "UPDATE Grade SET Average_Grade = @Grade WHERE Student_Id = @Id";
                }
                else
                {
                    //No record exists, so we INSERT
                    saveSql = "INSERT INTO Grade (Student_Id, Average_Grade) VALUES (@Id, @Grade)";
                }

                SqlCommand saveCmd = new SqlCommand(saveSql, conn);
                saveCmd.Parameters.AddWithValue("@Id", studentId);
                saveCmd.Parameters.AddWithValue("@Grade", grade);

                //ExecuteNonQuery is called to run the INSERT or UPDATE command
                saveCmd.ExecuteNonQuery();
    }
            catch (Exception ex)
            {
                throw new Exception("Error saving grade: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
    }
}
