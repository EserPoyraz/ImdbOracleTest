namespace ImdbOracleTest.DTOs
{
    public class TitleDetailDto
    {
        public string TitleId { get; set; }
        public string TitleType { get; set; }
        public string PrimaryTitle { get; set; }
        public string OriginalTitle { get; set; }
        public int IsAdult { get; set; }
        public int StartYear { get; set; }
        public int EndYear { get; set; }
        public int RuntimeMinutes { get; set; }
        public List<string> Genres { get; set; }
        public List<string> Directors { get; set; }
        public List<string> Writers { get; set; }
        public List<ActorDto> Actors { get; set; }

        public float? Rating { get; set; }
        public int? NumVotes { get; set; }
        // ✅ Yeni alan:
        public List<EpisodeDto>? Episodes { get; set; }
    }
}
