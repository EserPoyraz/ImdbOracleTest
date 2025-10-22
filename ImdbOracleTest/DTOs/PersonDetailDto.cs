namespace ImdbOracleTest.DTOs
{
    public class PersonDetailDto
    {
        public string NameId { get; set; }
        public string Name { get; set; }
        public List<string> Professions { get; set; }
        public List<TitleSummaryDto> Titles { get; set; }
    }
}
