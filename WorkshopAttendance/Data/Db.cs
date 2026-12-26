using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using WorkshopAttendance.Models;

namespace WorkshopAttendance.Data
{
    public static class Db
    {
        private static string ConnectionString { get { return ConfigurationManager.ConnectionStrings["WorkshopDb"].ConnectionString; } }
        public static SqlConnection Open()
        {
            var c = new SqlConnection(ConnectionString);
            c.Open();
            return c;
        }
        public static string Hash(string value)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(value ?? ""));
                var sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
        public static SessionUser Login(string login, string password)
        {
            using (var c = Open())
            using (var cmd = new SqlCommand(@"SELECT u.UserId,u.Login,u.Role,u.EmployeeId,
                ISNULL(e.LastName+' '+e.FirstName+' '+ISNULL(e.MiddleName,''),u.Login) DisplayName
                FROM dbo.Users u LEFT JOIN dbo.Employees e ON e.EmployeeId=u.EmployeeId
                WHERE u.Login=@login AND u.PasswordHash=@hash AND u.IsActive=1", c))
            {
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@hash", Hash(password));
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    return new SessionUser { UserId=(int)r["UserId"], Login=(string)r["Login"], Role=(string)r["Role"],
                        EmployeeId=r["EmployeeId"] == DBNull.Value ? (int?)null : (int)r["EmployeeId"],
                        DisplayName=(string)r["DisplayName"] };
                }
            }
        }
        public static DataTable Attendance(SessionUser user, string search, string status, DateTime? from, DateTime? to)
        {
            using (var c=Open())
            using (var cmd=new SqlCommand())
            {
                cmd.Connection=c;
                string sql=@"SELECT a.AttendanceId,a.EmployeeId,e.LastName+' '+e.FirstName+' '+ISNULL(e.MiddleName,'') AS [Сотрудник],
                    e.Position AS [Должность],a.WorkDate AS [Дата],a.TimeIn AS [Приход],a.TimeOut AS [Уход],
                    a.Status AS [Статус],a.Note AS [Примечание]
                    FROM dbo.Attendance a INNER JOIN dbo.Employees e ON e.EmployeeId=a.EmployeeId
                    WHERE 1=1";
                if (user.Role=="Пользователь") { sql+=" AND a.EmployeeId=@employee"; cmd.Parameters.AddWithValue("@employee", user.EmployeeId ?? -1); }
                if (!String.IsNullOrWhiteSpace(search)) { sql+=" AND (e.LastName LIKE @s OR e.FirstName LIKE @s OR e.Position LIKE @s)"; cmd.Parameters.AddWithValue("@s","%"+search+"%"); }
                if (!String.IsNullOrWhiteSpace(status) && status!="Все") { sql+=" AND a.Status=@status"; cmd.Parameters.AddWithValue("@status",status); }
                if (from.HasValue) { sql+=" AND a.WorkDate>=@from"; cmd.Parameters.AddWithValue("@from",from.Value.Date); }
                if (to.HasValue) { sql+=" AND a.WorkDate<@to"; cmd.Parameters.AddWithValue("@to",to.Value.Date.AddDays(1)); }
                sql+=" ORDER BY a.WorkDate DESC,a.TimeIn DESC";
                cmd.CommandText=sql;
                var dt=new DataTable(); using(var da=new SqlDataAdapter(cmd)) da.Fill(dt); return dt;
            }
        }
        public static DataTable Employees()
        {
            using(var c=Open()) using(var da=new SqlDataAdapter("SELECT EmployeeId AS [ID],LastName AS [Фамилия],FirstName AS [Имя],MiddleName AS [Отчество],Position AS [Должность],Phone AS [Телефон],IsActive AS [Работает] FROM dbo.Employees ORDER BY LastName",c))
            { var dt=new DataTable(); da.Fill(dt); return dt; }
        }
        public static void AddAttendance(int employeeId, DateTime date, TimeSpan? timeIn, TimeSpan? timeOut, string status, string note, int userId)
        {
            using(var c=Open()) using(var cmd=new SqlCommand(@"INSERT dbo.Attendance(EmployeeId,WorkDate,TimeIn,TimeOut,Status,Note,CreatedBy)
                VALUES(@e,@d,@i,@o,@s,@n,@u)",c))
            {
                cmd.Parameters.AddWithValue("@e",employeeId); cmd.Parameters.AddWithValue("@d",date.Date);
                cmd.Parameters.AddWithValue("@i",(object)timeIn ?? DBNull.Value); cmd.Parameters.AddWithValue("@o",(object)timeOut ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@s",status); cmd.Parameters.AddWithValue("@n",(object)note ?? DBNull.Value); cmd.Parameters.AddWithValue("@u",userId); cmd.ExecuteNonQuery();
            }
        }
        public static void AddEmployee(string last, string first, string middle, string position, string phone)
        {
            using(var c=Open()) using(var cmd=new SqlCommand(@"INSERT dbo.Employees(LastName,FirstName,MiddleName,Position,Phone) VALUES(@l,@f,@m,@p,@ph)",c))
            { cmd.Parameters.AddWithValue("@l",last); cmd.Parameters.AddWithValue("@f",first); cmd.Parameters.AddWithValue("@m",(object)middle??DBNull.Value); cmd.Parameters.AddWithValue("@p",position); cmd.Parameters.AddWithValue("@ph",(object)phone??DBNull.Value); cmd.ExecuteNonQuery(); }
        }
    }
}
