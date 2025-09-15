namespace inr.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string? Phone { get; set; }
        public decimal? Weight { get; set; }
        public decimal? Height { get; set; }
        public decimal? Creatinine { get; set; }
        public int? Age { get; set; }
        public string? Gender { get; set; }
        public string? Location { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class OtpCode
    {
        public int OtpId { get; set; }
        public string Email { get; set; } = "";
        public string Code { get; set; } = "";
        public DateTime Expiry { get; set; }
        public bool IsUsed { get; set; } = false;
    }

    public class Entry
    {
        public int EntryId { get; set; }
        public int UserId { get; set; }
        public DateTime EntryDate { get; set; }
        public decimal NumberValue { get; set; }
        public decimal WarfarinDoseMg { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User? User { get; set; }
    }

    public class Alert
    {
        public int AlertId { get; set; }
        public int UserId { get; set; }
        public int EntryId { get; set; }
        public DateTime TriggeredAt { get; set; } = DateTime.UtcNow;
        public string Message { get; set; } = "";

        public User? User { get; set; }
        public Entry? Entry { get; set; }
    }

}
