namespace Mission10Backend.Models
{
    // Represents one record from the Bowlers table
    public class Bowler
    {
        public int BowlerID { get; set; }
        public string? BowlerLastName { get; set; }
        public string? BowlerFirstName { get; set; }
        public string? BowlerMiddleInit { get; set; }
        public string? BowlerAddress { get; set; }
        public string? BowlerCity { get; set; }
        public string? BowlerState { get; set; }
        public string? BowlerZip { get; set; }
        public string? BowlerPhoneNumber { get; set; }

        // Foreign key to Teams table
        public int? TeamID { get; set; }

        // Navigation property
        public Team? Team { get; set; }
    }
}