namespace ImdbOracleTest.DTOs
{
    public class AddPersonRequestDto
    {
        public string NId { get; set; }
        public string Name { get; set; }
        public int BirthYear { get; set; }
        public int? DeathYear { get; set; }
        public List<int> ProfessionIds { get; set; } = new List<int>();
    }
}