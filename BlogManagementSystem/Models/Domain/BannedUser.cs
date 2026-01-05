namespace BlogManagementSystem.Models
{
    public class BannedUser
    {
        public int Id { get; set; }
        public string? UserId { get; set; } 
        public DateTime BannedDate { get; set; }
        public DateTime? BannedUntil { get; set; }
        public string? Reason { get; set; } = "Admin tarafından banlandi";  
    }
}