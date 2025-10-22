namespace ImdbOracleTest.DTOs
{
    public class EpisodeDto
    {
        public string TitleId { get; set; }
        public string PrimaryTitle { get; set; }
        public int SeasonNumber { get; set; }
        public int EpisodeNumber { get; set; }
        public string ParentTitleId { get; set; }
        public string ParentPrimaryTitle { get; set; }
        public int RuntimeMinutes { get; set; }
    }
}
