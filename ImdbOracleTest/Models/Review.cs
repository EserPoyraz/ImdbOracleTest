namespace ImdbOracleTest.Models
{
    public class Review
    {
        public int ReviewId { get; set; }
        public int UserId { get; set; }
        public string TitleId { get; set; }
        public string Comment { get; set; }
        public float? Rating { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
