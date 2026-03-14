namespace Mission10Backend.DTOs
{
    // This is the exact data we want to send to React
    public class BowlerDto
    {
        public string BowlerFirstName { get; set; } = "";
        public string BowlerMiddleInit { get; set; } = "";
        public string BowlerLastName { get; set; } = "";
        public string TeamName { get; set; } = "";
        public string BowlerAddress { get; set; } = "";
        public string BowlerCity { get; set; } = "";
        public string BowlerState { get; set; } = "";
        public string BowlerZip { get; set; } = "";
        public string BowlerPhoneNumber { get; set; } = "";
    }
}