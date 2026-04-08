using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace NefteAvtomatika
{
    // =============================================
    // Модели данных
    // =============================================

    public class Department
    {
        public int DepartmentId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public override string ToString() => Name;
    }

    public class Employee
    {
        public int EmployeeId { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Position { get; set; }
        public string Phone { get; set; }
        public DateTime HireDate { get; set; }
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }

        // Полное ФИО для отображения в таблице
        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
    }

    // =============================================
    // Класс для работы с базой данных
    // =============================================

    public class DatabaseHelper
    {
        // ЗАМЕНИТЕ строку подключения на свою!
        // Server=ИМЯ_ВАШЕГО_СЕРВЕРА;Database=NefteAvtomatika;Integrated Security=True;
        private static string connectionString =
            @"Server=KOMP-TEDDY;Database=NefteAvtomatika;Integrated Security=True;";

        // --- Получить все отделы ---
        public static List<Department> GetDepartments()
        {
            var list = new List<Department>();
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("SELECT DepartmentId, Name, Description FROM Departments ORDER BY Name", conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Department
                        {
                            DepartmentId = reader.GetInt32(0),
                            Name         = reader.GetString(1),
                            Description  = reader.IsDBNull(2) ? "" : reader.GetString(2)
                        });
                    }
                }
            }
            return list;
        }

        // --- Добавить отдел ---
        public static void AddDepartment(Department d)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(
                "INSERT INTO Departments (Name, Description) VALUES (@n, @d)", conn))
            {
                cmd.Parameters.AddWithValue("@n", d.Name);
                cmd.Parameters.AddWithValue("@d", (object)d.Description ?? DBNull.Value);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // --- Обновить отдел ---
        public static void UpdateDepartment(Department d)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(
                "UPDATE Departments SET Name=@n, Description=@d WHERE DepartmentId=@id", conn))
            {
                cmd.Parameters.AddWithValue("@n",  d.Name);
                cmd.Parameters.AddWithValue("@d",  (object)d.Description ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", d.DepartmentId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // --- Удалить отдел ---
        public static bool DeleteDepartment(int id)
        {
            // Нельзя удалить отдел, если в нём есть сотрудники
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var check = new SqlCommand(
                    "SELECT COUNT(*) FROM Employees WHERE DepartmentId=@id", conn))
                {
                    check.Parameters.AddWithValue("@id", id);
                    int count = (int)check.ExecuteScalar();
                    if (count > 0) return false;
                }
                using (var cmd = new SqlCommand(
                    "DELETE FROM Departments WHERE DepartmentId=@id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            return true;
        }

        // --- Получить всех сотрудников (с именем отдела) ---
        public static List<Employee> GetEmployees()
        {
            var list = new List<Employee>();
            string sql = @"
                SELECT e.EmployeeId, e.LastName, e.FirstName, e.MiddleName,
                       e.Position, e.Phone, e.HireDate, e.DepartmentId, d.Name
                FROM Employees e
                JOIN Departments d ON e.DepartmentId = d.DepartmentId
                ORDER BY e.LastName, e.FirstName";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Employee
                        {
                            EmployeeId     = reader.GetInt32(0),
                            LastName       = reader.GetString(1),
                            FirstName      = reader.GetString(2),
                            MiddleName     = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            Position       = reader.GetString(4),
                            Phone          = reader.IsDBNull(5) ? "" : reader.GetString(5),
                            HireDate       = reader.GetDateTime(6),
                            DepartmentId   = reader.GetInt32(7),
                            DepartmentName = reader.GetString(8)
                        });
                    }
                }
            }
            return list;
        }

        // --- Добавить сотрудника ---
        public static void AddEmployee(Employee e)
        {
            string sql = @"INSERT INTO Employees
                (LastName, FirstName, MiddleName, Position, Phone, HireDate, DepartmentId)
                VALUES (@ln, @fn, @mn, @pos, @phone, @date, @depId)";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ln",    e.LastName);
                cmd.Parameters.AddWithValue("@fn",    e.FirstName);
                cmd.Parameters.AddWithValue("@mn",    (object)e.MiddleName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@pos",   e.Position);
                cmd.Parameters.AddWithValue("@phone", (object)e.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@date",  e.HireDate);
                cmd.Parameters.AddWithValue("@depId", e.DepartmentId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // --- Обновить сотрудника ---
        public static void UpdateEmployee(Employee e)
        {
            string sql = @"UPDATE Employees SET
                LastName=@ln, FirstName=@fn, MiddleName=@mn,
                Position=@pos, Phone=@phone, HireDate=@date, DepartmentId=@depId
                WHERE EmployeeId=@id";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@ln",    e.LastName);
                cmd.Parameters.AddWithValue("@fn",    e.FirstName);
                cmd.Parameters.AddWithValue("@mn",    (object)e.MiddleName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@pos",   e.Position);
                cmd.Parameters.AddWithValue("@phone", (object)e.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@date",  e.HireDate);
                cmd.Parameters.AddWithValue("@depId", e.DepartmentId);
                cmd.Parameters.AddWithValue("@id",    e.EmployeeId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // --- Удалить сотрудника ---
        public static void DeleteEmployee(int id)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(
                "DELETE FROM Employees WHERE EmployeeId=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // --- Проверка соединения ---
        public static bool TestConnection()
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        // --- Изменить строку подключения (из настроек) ---
        public static void SetConnectionString(string cs)
        {
            connectionString = cs;
        }

        public static string GetConnectionString() => connectionString;
    }
}
