namespace WorkshopAttendance.Models
{
    public class SessionUser
    {
        public int UserId { get; set; }
        public string Login { get; set; }
        public string Role { get; set; }
        public int? EmployeeId { get; set; }
        public string DisplayName { get; set; }
    }
}
