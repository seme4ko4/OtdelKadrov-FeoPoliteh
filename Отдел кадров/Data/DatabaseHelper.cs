using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;
using OtdelKadrov.Models;

namespace OtdelKadrov.Data;

/// <summary>
/// Класс для работы с базой данных SQLite «Отдел кадров».
/// Обеспечивает инициализацию схемы, авторизацию и CRUD-операции.
/// </summary>
public static class DatabaseHelper
{
    private static readonly string DbPath = Path.Combine(AppContext.BaseDirectory, "otdel_kadrov.db");
    private static readonly string SqlScriptPath = Path.Combine(AppContext.BaseDirectory, "Database", "schema_and_seed.sql");

    private static string ConnectionString => $"Data Source={DbPath};Foreign Keys=True;";

    /// <summary>
    /// Открывает соединение с БД и гарантирует включение проверки внешних ключей.
    /// </summary>
    public static SqliteConnection OpenConnection()
    {
        var conn = new SqliteConnection(ConnectionString);
        conn.Open();

        // Переопределяем LIKE для регистронезависимого поиска по кириллице (SQLite по умолчанию учитывает регистр для не-ASCII)
        conn.CreateFunction("LIKE", (string? pattern, string? input) =>
        {
            if (pattern is null || input is null) return false;
            string p = pattern.Trim('%');
            if (pattern.StartsWith('%') && pattern.EndsWith('%') && !p.Contains('%') && !p.Contains('_'))
            {
                return input.Contains(p, StringComparison.OrdinalIgnoreCase);
            }
            var regexPattern = "^" + Regex.Escape(pattern).Replace("%", ".*").Replace("_", ".") + "$";
            return Regex.IsMatch(input, regexPattern, RegexOptions.IgnoreCase | RegexOptions.Singleline);
        });

        using var pragma = conn.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON;";
        pragma.ExecuteNonQuery();
        return conn;
    }

    /// <summary>
    /// Создаёт и наполняет базу данных из SQL-скрипта, если таблицы ещё не созданы.
    /// </summary>
    public static void InitializeDatabase()
    {
        bool needSeed = !File.Exists(DbPath);

        using var conn = OpenConnection();

        if (!needSeed)
        {
            using var checkCmd = conn.CreateCommand();
            checkCmd.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='Employees';";
            var count = Convert.ToInt32(checkCmd.ExecuteScalar());
            needSeed = count == 0;
        }

        if (needSeed)
        {
            if (!File.Exists(SqlScriptPath))
            {
                throw new FileNotFoundException($"Не найден SQL-скрипт инициализации базы данных: {SqlScriptPath}");
            }

            string sql = File.ReadAllText(SqlScriptPath, Encoding.UTF8);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
    }

    /// <summary>
    /// Вычисляет SHA-256 хэш пароля в нижнем регистре.
    /// </summary>
    public static string HashPassword(string password)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    /// <summary>
    /// Проверяет логин и пароль пользователя. Возвращает объект сессии или null.
    /// </summary>
    public static UserSession? Authenticate(string login, string password)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = """
            SELECT Id, Login, FullName, Role, IsActive
            FROM Users
            WHERE Login = @login AND PasswordHash = @hash
            LIMIT 1;
            """;
        cmd.Parameters.AddWithValue("@login", login.Trim());
        cmd.Parameters.AddWithValue("@hash", HashPassword(password));

        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
            return null;

        if (reader.GetInt32(4) == 0)
            throw new InvalidOperationException("Учётная запись отключена администратором.");

        return new UserSession
        {
            Id = reader.GetInt32(0),
            Login = reader.GetString(1),
            FullName = reader.GetString(2),
            Role = reader.GetString(3)
        };
    }

    // Выполняет SQL-запрос SELECT и возвращает результат в виде DataTable
    private static DataTable ExecuteTable(string sql, params (string name, object value)[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (name, value) in parameters)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }

        using var reader = cmd.ExecuteReader();
        var table = new DataTable();
        for (int i = 0; i < reader.FieldCount; i++)
        {
            table.Columns.Add(reader.GetName(i), reader.GetFieldType(i));
        }

        var values = new object[reader.FieldCount];
        while (reader.Read())
        {
            reader.GetValues(values);
            table.Rows.Add(values);
        }

        return table;
    }

    // Выполняет SQL-команду изменения данных (INSERT, UPDATE, DELETE)
    private static void ExecuteNonQuery(string sql, params (string name, object? value)[] parameters)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        foreach (var (name, value) in parameters)
        {
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
        }
        cmd.ExecuteNonQuery();
    }

    // ==================== СПРАВОЧНИКИ ДЛЯ COMBOBOX ====================

    public static DataTable GetDepartmentLookup() =>
        ExecuteTable("SELECT Id, Name FROM Departments ORDER BY Name;");

    public static DataTable GetPositionLookup() =>
        ExecuteTable("SELECT Id, Title FROM Positions ORDER BY Title;");

    public static DataTable GetEmployeeLookup() =>
        ExecuteTable("SELECT Id, FullName FROM Employees ORDER BY FullName;");

    // ==================== СОТРУДНИКИ ====================

    public static DataTable GetEmployees(string searchText = "", int? departmentId = null, string? statusFilter = null)
    {
        var sb = new StringBuilder("""
            SELECT
                e.Id AS "ID",
                e.FullName AS "ФИО",
                e.BirthDate AS "Дата рождения",
                e.Gender AS "Пол",
                d.Name AS "Подразделение",
                p.Title AS "Должность",
                p.BaseSalary AS "Оклад (руб.)",
                e.HireDate AS "Дата приёма",
                e.ExperienceYears AS "Стаж (лет)",
                e.Status AS "Статус",
                e.Phone AS "Телефон",
                e.Email AS "E-mail"
            FROM Employees e
            INNER JOIN Departments d ON e.DepartmentId = d.Id
            INNER JOIN Positions p ON e.PositionId = p.Id
            WHERE 1=1
            """);

        var parameters = new List<(string, object)>();

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            sb.Append(" AND (e.FullName LIKE @q OR d.Name LIKE @q OR p.Title LIKE @q OR e.Phone LIKE @q OR e.Email LIKE @q)");
            parameters.Add(("@q", $"%{searchText.Trim()}%"));
        }

        if (departmentId.HasValue && departmentId.Value > 0)
        {
            sb.Append(" AND e.DepartmentId = @deptId");
            parameters.Add(("@deptId", departmentId.Value));
        }

        if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "Все")
        {
            sb.Append(" AND e.Status = @status");
            parameters.Add(("@status", statusFilter));
        }

        sb.Append(" ORDER BY e.FullName;");
        return ExecuteTable(sb.ToString(), parameters.ToArray());
    }

    public static DataRow? GetEmployeeById(int id)
    {
        var dt = ExecuteTable("SELECT * FROM Employees WHERE Id = @id;", ("@id", id));
        return dt.Rows.Count > 0 ? dt.Rows[0] : null;
    }

    public static void SaveEmployee(
        int? id,
        string fullName,
        string birthDate,
        string gender,
        string? phone,
        string? email,
        string hireDate,
        int experienceYears,
        string status,
        int departmentId,
        int positionId)
    {
        int savedEmployeeId;
        if (id is null)
        {
            using var conn = OpenConnection();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = """
                INSERT INTO Employees (FullName, BirthDate, Gender, Phone, Email, HireDate, ExperienceYears, Status, DepartmentId, PositionId)
                VALUES (@fullName, @birthDate, @gender, @phone, @email, @hireDate, @exp, @status, @deptId, @posId);
                SELECT last_insert_rowid();
                """;
            cmd.Parameters.AddWithValue("@fullName", fullName.Trim());
            cmd.Parameters.AddWithValue("@birthDate", birthDate);
            cmd.Parameters.AddWithValue("@gender", gender);
            cmd.Parameters.AddWithValue("@phone", (object?) (string.IsNullOrWhiteSpace(phone) ? null : phone.Trim()) ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@email", (object?) (string.IsNullOrWhiteSpace(email) ? null : email.Trim()) ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@hireDate", hireDate);
            cmd.Parameters.AddWithValue("@exp", experienceYears);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@deptId", departmentId);
            cmd.Parameters.AddWithValue("@posId", positionId);
            savedEmployeeId = Convert.ToInt32(cmd.ExecuteScalar());
        }
        else
        {
            savedEmployeeId = id.Value;
            ExecuteNonQuery("""
                UPDATE Employees SET
                    FullName = @fullName,
                    BirthDate = @birthDate,
                    Gender = @gender,
                    Phone = @phone,
                    Email = @email,
                    HireDate = @hireDate,
                    ExperienceYears = @exp,
                    Status = @status,
                    DepartmentId = @deptId,
                    PositionId = @posId
                WHERE Id = @id;
                """,
                ("@id", savedEmployeeId),
                ("@fullName", fullName.Trim()),
                ("@birthDate", birthDate),
                ("@gender", gender),
                ("@phone", string.IsNullOrWhiteSpace(phone) ? null : phone.Trim()),
                ("@email", string.IsNullOrWhiteSpace(email) ? null : email.Trim()),
                ("@hireDate", hireDate),
                ("@exp", experienceYears),
                ("@status", status),
                ("@deptId", departmentId),
                ("@posId", positionId));
        }

        // Автоматическое создание записи в «Отпуска и больничные» при переводе сотрудника в отпуск или на больничный
        if (status == "На больничном" || status == "В отпуске")
        {
            string leaveType = status == "На больничном" ? "Больничный" : "Ежегодный отпуск";
            string today = DateTime.Today.ToString("yyyy-MM-dd");
            string endDate = DateTime.Today.AddDays(status == "На больничном" ? 7 : 14).ToString("yyyy-MM-dd");

            var existing = ExecuteTable("""
                SELECT Id FROM Leaves
                WHERE EmployeeId = @empId AND LeaveType = @type AND EndDate >= @today
                LIMIT 1;
                """,
                ("@empId", savedEmployeeId),
                ("@type", leaveType),
                ("@today", today));

            if (existing.Rows.Count == 0)
            {
                ExecuteNonQuery("""
                    INSERT INTO Leaves (EmployeeId, LeaveType, StartDate, EndDate, Note)
                    VALUES (@empId, @type, @start, @end, @note);
                    """,
                    ("@empId", savedEmployeeId),
                    ("@type", leaveType),
                    ("@start", today),
                    ("@end", endDate),
                    ("@note", "Автоматически создано при смене статуса сотрудника"));
            }
        }
    }

    public static void DeleteEmployee(int id) =>
        ExecuteNonQuery("DELETE FROM Employees WHERE Id = @id;", ("@id", id));

    // ==================== ПОДРАЗДЕЛЕНИЯ ====================

    public static DataTable GetDepartments(string searchText = "")
    {
        var sb = new StringBuilder("""
            SELECT
                d.Id AS "ID",
                d.Code AS "Код",
                d.Name AS "Наименование",
                d.HeadName AS "Руководитель",
                d.Phone AS "Телефон",
                d.Room AS "Кабинет",
                (SELECT COUNT(*) FROM Employees e WHERE e.DepartmentId = d.Id) AS "Сотрудников"
            FROM Departments d
            WHERE 1=1
            """);

        var parameters = new List<(string, object)>();
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            sb.Append(" AND (d.Code LIKE @q OR d.Name LIKE @q OR d.HeadName LIKE @q)");
            parameters.Add(("@q", $"%{searchText.Trim()}%"));
        }

        sb.Append(" ORDER BY d.Name;");
        return ExecuteTable(sb.ToString(), parameters.ToArray());
    }

    public static DataRow? GetDepartmentById(int id)
    {
        var dt = ExecuteTable("SELECT * FROM Departments WHERE Id = @id;", ("@id", id));
        return dt.Rows.Count > 0 ? dt.Rows[0] : null;
    }

    public static void SaveDepartment(int? id, string code, string name, string headName, string? phone, string? room)
    {
        if (id is null)
        {
            ExecuteNonQuery("""
                INSERT INTO Departments (Code, Name, HeadName, Phone, Room)
                VALUES (@code, @name, @headName, @phone, @room);
                """,
                ("@code", code.Trim()),
                ("@name", name.Trim()),
                ("@headName", headName.Trim()),
                ("@phone", string.IsNullOrWhiteSpace(phone) ? null : phone.Trim()),
                ("@room", string.IsNullOrWhiteSpace(room) ? null : room.Trim()));
        }
        else
        {
            ExecuteNonQuery("""
                UPDATE Departments SET
                    Code = @code,
                    Name = @name,
                    HeadName = @headName,
                    Phone = @phone,
                    Room = @room
                WHERE Id = @id;
                """,
                ("@id", id.Value),
                ("@code", code.Trim()),
                ("@name", name.Trim()),
                ("@headName", headName.Trim()),
                ("@phone", string.IsNullOrWhiteSpace(phone) ? null : phone.Trim()),
                ("@room", string.IsNullOrWhiteSpace(room) ? null : room.Trim()));
        }
    }

    public static void DeleteDepartment(int id) =>
        ExecuteNonQuery("DELETE FROM Departments WHERE Id = @id;", ("@id", id));

    // ==================== ДОЛЖНОСТИ ====================

    public static DataTable GetPositions(string searchText = "")
    {
        var sb = new StringBuilder("""
            SELECT
                p.Id AS "ID",
                p.Title AS "Должность",
                p.Category AS "Категория",
                p.BaseSalary AS "Базовый оклад (руб.)",
                (SELECT COUNT(*) FROM Employees e WHERE e.PositionId = p.Id) AS "Сотрудников"
            FROM Positions p
            WHERE 1=1
            """);

        var parameters = new List<(string, object)>();
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            sb.Append(" AND (p.Title LIKE @q OR p.Category LIKE @q)");
            parameters.Add(("@q", $"%{searchText.Trim()}%"));
        }

        sb.Append(" ORDER BY p.Title;");
        return ExecuteTable(sb.ToString(), parameters.ToArray());
    }

    public static DataRow? GetPositionById(int id)
    {
        var dt = ExecuteTable("SELECT * FROM Positions WHERE Id = @id;", ("@id", id));
        return dt.Rows.Count > 0 ? dt.Rows[0] : null;
    }

    public static void SavePosition(int? id, string title, string category, decimal baseSalary)
    {
        if (id is null)
        {
            ExecuteNonQuery("""
                INSERT INTO Positions (Title, Category, BaseSalary)
                VALUES (@title, @category, @salary);
                """,
                ("@title", title.Trim()),
                ("@category", category.Trim()),
                ("@salary", baseSalary));
        }
        else
        {
            ExecuteNonQuery("""
                UPDATE Positions SET
                    Title = @title,
                    Category = @category,
                    BaseSalary = @salary
                WHERE Id = @id;
                """,
                ("@id", id.Value),
                ("@title", title.Trim()),
                ("@category", category.Trim()),
                ("@salary", baseSalary));
        }
    }

    public static void DeletePosition(int id) =>
        ExecuteNonQuery("DELETE FROM Positions WHERE Id = @id;", ("@id", id));

    // ==================== КАДРОВЫЕ ПРИКАЗЫ ====================

    public static DataTable GetOrders(string searchText = "", string? orderTypeFilter = null)
    {
        var sb = new StringBuilder("""
            SELECT
                o.Id AS "ID",
                o.OrderNumber AS "Номер приказа",
                o.OrderDate AS "Дата приказа",
                o.OrderType AS "Тип приказа",
                e.FullName AS "Сотрудник",
                o.Reason AS "Основание / примечание"
            FROM Orders o
            INNER JOIN Employees e ON o.EmployeeId = e.Id
            WHERE 1=1
            """);

        var parameters = new List<(string, object)>();
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            sb.Append(" AND (o.OrderNumber LIKE @q OR e.FullName LIKE @q OR o.Reason LIKE @q)");
            parameters.Add(("@q", $"%{searchText.Trim()}%"));
        }

        if (!string.IsNullOrWhiteSpace(orderTypeFilter) && orderTypeFilter != "Все")
        {
            sb.Append(" AND o.OrderType = @type");
            parameters.Add(("@type", orderTypeFilter));
        }

        sb.Append(" ORDER BY o.OrderDate DESC, o.Id DESC;");
        return ExecuteTable(sb.ToString(), parameters.ToArray());
    }

    public static DataRow? GetOrderById(int id)
    {
        var dt = ExecuteTable("SELECT * FROM Orders WHERE Id = @id;", ("@id", id));
        return dt.Rows.Count > 0 ? dt.Rows[0] : null;
    }

    public static void SaveOrder(int? id, string orderNumber, string orderDate, string orderType, int employeeId, string? reason)
    {
        if (id is null)
        {
            ExecuteNonQuery("""
                INSERT INTO Orders (OrderNumber, OrderDate, OrderType, EmployeeId, Reason)
                VALUES (@num, @date, @type, @empId, @reason);
                """,
                ("@num", orderNumber.Trim()),
                ("@date", orderDate),
                ("@type", orderType),
                ("@empId", employeeId),
                ("@reason", string.IsNullOrWhiteSpace(reason) ? null : reason.Trim()));
        }
        else
        {
            ExecuteNonQuery("""
                UPDATE Orders SET
                    OrderNumber = @num,
                    OrderDate = @date,
                    OrderType = @type,
                    EmployeeId = @empId,
                    Reason = @reason
                WHERE Id = @id;
                """,
                ("@id", id.Value),
                ("@num", orderNumber.Trim()),
                ("@date", orderDate),
                ("@type", orderType),
                ("@empId", employeeId),
                ("@reason", string.IsNullOrWhiteSpace(reason) ? null : reason.Trim()));
        }
    }

    public static void DeleteOrder(int id) =>
        ExecuteNonQuery("DELETE FROM Orders WHERE Id = @id;", ("@id", id));

    // ==================== ОТПУСКА И БОЛЬНИЧНЫЕ ====================

    public static DataTable GetLeaves(string searchText = "", string? leaveTypeFilter = null)
    {
        var sb = new StringBuilder("""
            SELECT
                l.Id AS "ID",
                e.FullName AS "Сотрудник",
                l.LeaveType AS "Вид отсутствия",
                l.StartDate AS "Дата начала",
                l.EndDate AS "Дата окончания",
                l.Note AS "Примечание"
            FROM Leaves l
            INNER JOIN Employees e ON l.EmployeeId = e.Id
            WHERE 1=1
            """);

        var parameters = new List<(string, object)>();
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            sb.Append(" AND (e.FullName LIKE @q OR l.Note LIKE @q)");
            parameters.Add(("@q", $"%{searchText.Trim()}%"));
        }

        if (!string.IsNullOrWhiteSpace(leaveTypeFilter) && leaveTypeFilter != "Все")
        {
            sb.Append(" AND l.LeaveType = @type");
            parameters.Add(("@type", leaveTypeFilter));
        }

        sb.Append(" ORDER BY l.StartDate DESC, l.Id DESC;");
        return ExecuteTable(sb.ToString(), parameters.ToArray());
    }

    public static DataRow? GetLeaveById(int id)
    {
        var dt = ExecuteTable("SELECT * FROM Leaves WHERE Id = @id;", ("@id", id));
        return dt.Rows.Count > 0 ? dt.Rows[0] : null;
    }

    public static void SaveLeave(int? id, int employeeId, string leaveType, string startDate, string endDate, string? note)
    {
        if (id is null)
        {
            ExecuteNonQuery("""
                INSERT INTO Leaves (EmployeeId, LeaveType, StartDate, EndDate, Note)
                VALUES (@empId, @type, @start, @end, @note);
                """,
                ("@empId", employeeId),
                ("@type", leaveType),
                ("@start", startDate),
                ("@end", endDate),
                ("@note", string.IsNullOrWhiteSpace(note) ? null : note.Trim()));
        }
        else
        {
            ExecuteNonQuery("""
                UPDATE Leaves SET
                    EmployeeId = @empId,
                    LeaveType = @type,
                    StartDate = @start,
                    EndDate = @end,
                    Note = @note
                WHERE Id = @id;
                """,
                ("@id", id.Value),
                ("@empId", employeeId),
                ("@type", leaveType),
                ("@start", startDate),
                ("@end", endDate),
                ("@note", string.IsNullOrWhiteSpace(note) ? null : note.Trim()));
        }

        // Если отпуск или больничный действует на текущую дату — автоматически обновляем статус сотрудника
        if (DateTime.TryParse(startDate, out var dtStart) &&
            DateTime.TryParse(endDate, out var dtEnd) &&
            DateTime.Today >= dtStart.Date &&
            DateTime.Today <= dtEnd.Date)
        {
            string newStatus = leaveType == "Больничный" ? "На больничном" : "В отпуске";
            ExecuteNonQuery("""
                UPDATE Employees SET Status = @status
                WHERE Id = @empId AND Status != 'Уволен';
                """,
                ("@status", newStatus),
                ("@empId", employeeId));
        }
    }

    public static void DeleteLeave(int id) =>
        ExecuteNonQuery("DELETE FROM Leaves WHERE Id = @id;", ("@id", id));

    // ==================== ПОЛЬЗОВАТЕЛИ СИСТЕМЫ ====================

    public static DataTable GetUsers(string searchText = "")
    {
        var sb = new StringBuilder("""
            SELECT
                Id AS "ID",
                Login AS "Логин",
                FullName AS "ФИО",
                CASE WHEN Role = 'Admin' THEN 'Администратор' ELSE 'Пользователь' END AS "Роль",
                CASE WHEN IsActive = 1 THEN 'Активен' ELSE 'Заблокирован' END AS "Статус",
                CreatedAt AS "Дата создания"
            FROM Users
            WHERE 1=1
            """);

        var parameters = new List<(string, object)>();
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            sb.Append(" AND (Login LIKE @q OR FullName LIKE @q)");
            parameters.Add(("@q", $"%{searchText.Trim()}%"));
        }

        sb.Append(" ORDER BY Id;");
        return ExecuteTable(sb.ToString(), parameters.ToArray());
    }

    public static DataRow? GetUserById(int id)
    {
        var dt = ExecuteTable("SELECT * FROM Users WHERE Id = @id;", ("@id", id));
        return dt.Rows.Count > 0 ? dt.Rows[0] : null;
    }

    public static void SaveUser(int? id, string login, string? newPassword, string fullName, string role, bool isActive)
    {
        if (id is null)
        {
            if (string.IsNullOrWhiteSpace(newPassword))
                throw new ArgumentException("Для нового пользователя необходимо указать пароль.");

            ExecuteNonQuery("""
                INSERT INTO Users (Login, PasswordHash, FullName, Role, IsActive)
                VALUES (@login, @hash, @fullName, @role, @active);
                """,
                ("@login", login.Trim()),
                ("@hash", HashPassword(newPassword)),
                ("@fullName", fullName.Trim()),
                ("@role", role),
                ("@active", isActive ? 1 : 0));
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                ExecuteNonQuery("""
                    UPDATE Users SET
                        Login = @login,
                        PasswordHash = @hash,
                        FullName = @fullName,
                        Role = @role,
                        IsActive = @active
                    WHERE Id = @id;
                    """,
                    ("@id", id.Value),
                    ("@login", login.Trim()),
                    ("@hash", HashPassword(newPassword)),
                    ("@fullName", fullName.Trim()),
                    ("@role", role),
                    ("@active", isActive ? 1 : 0));
            }
            else
            {
                ExecuteNonQuery("""
                    UPDATE Users SET
                        Login = @login,
                        FullName = @fullName,
                        Role = @role,
                        IsActive = @active
                    WHERE Id = @id;
                    """,
                    ("@id", id.Value),
                    ("@login", login.Trim()),
                    ("@fullName", fullName.Trim()),
                    ("@role", role),
                    ("@active", isActive ? 1 : 0));
            }
        }
    }

    public static void DeleteUser(int id) =>
        ExecuteNonQuery("DELETE FROM Users WHERE Id = @id;", ("@id", id));
}
