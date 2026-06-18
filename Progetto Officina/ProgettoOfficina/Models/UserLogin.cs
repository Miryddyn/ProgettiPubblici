namespace ProgettoOfficina.Models
{
    public class UserLogin
    {
        public string? UserName{ get; set; }
        public string? Password { get; set; }
        public string? UserType { get; set; } // "Admin", "Employee", "Cliente"
    }
}
