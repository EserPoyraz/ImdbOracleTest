namespace ImdbOracleTest.DTOs
{
    public class AddEpisodeRequestDto
    {
        public string TitleId { get; set; }             // Yeni bölümün ID’si
        public string PrimaryTitle { get; set; }        // Yeni bölümün başlığı
        public int SeasonNumber { get; set; }
        public int EpisodeNumber { get; set; }
        public string ParentTitleId { get; set; }       // Hangi diziye ait?
        public int RuntimeMinutes { get; set; }
    }
}
