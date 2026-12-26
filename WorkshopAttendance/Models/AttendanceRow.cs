using System;
namespace WorkshopAttendance.Models
{
    public class AttendanceRow
    {
        public int AttendanceId { get; set; }
        public int EmployeeId { get; set; }
        public string FullName { get; set; }
        public string Position { get; set; }
        public DateTime WorkDate { get; set; }
        public TimeSpan? TimeIn { get; set; }
        public TimeSpan? TimeOut { get; set; }
        public string Status { get; set; }
        public string Note { get; set; }
    }
}
