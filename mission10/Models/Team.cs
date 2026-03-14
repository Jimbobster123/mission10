namespace Mission10Backend.Models
{
    // Represents one record from the Teams table
    public class Team
    {
        public int TeamID { get; set; }
        public string TeamName { get; set; } = "";

        // Navigation property: one team has many bowlers
        public List<Bowler> Bowlers { get; set; } = new List<Bowler>();
    }
}