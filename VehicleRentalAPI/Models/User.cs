namespace VehicleRentalAPI.Models
{
    public class User
    {
        public int UserID { get; set; } // This will be the Primary Key automatically
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Staff"; // "Admin" or "Staff"
        public string Status { get; set; } = "Active";
    }
}