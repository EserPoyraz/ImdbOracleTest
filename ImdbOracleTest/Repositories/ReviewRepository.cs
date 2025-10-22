using ImdbOracleTest.Models;
using Oracle.ManagedDataAccess.Client;

namespace ImdbOracleTest.Repositories
{
    public class ReviewRepository : BaseRepository
    {
        public ReviewRepository(IConfiguration configuration) : base(configuration) { }

        public async Task<List<Review>> GetByTitleId(string titleId)
        {
            var list = new List<Review>();
            using var conn = GetConnection();
            await conn.OpenAsync();

            var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Reviews WHERE TitleId = :titleId ORDER BY CreatedAt DESC";
            cmd.Parameters.Add(new OracleParameter("titleId", titleId));

            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Review
                {
                    ReviewId = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    TitleId = reader.GetString(2),
                    Comment = reader.GetString(3),
                    Rating = reader.IsDBNull(4) ? null : reader.GetFloat(4),
                    CreatedAt = reader.GetDateTime(5)
                });
            }

            return list;
        }
        public async Task AddReview(Review review)
        {
            using var conn = GetConnection();
            await conn.OpenAsync();

            var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Reviews (UserId, TitleId, Comments, Rating)
                            VALUES (:userId, :titleId, :comments, :rating)";
            cmd.Parameters.Add(new OracleParameter("userId", review.UserId));
            cmd.Parameters.Add(new OracleParameter("titleId", review.TitleId));
            cmd.Parameters.Add(new OracleParameter("comments  ", review.Comment));
            cmd.Parameters.Add(new OracleParameter("rating", review.Rating));

            await cmd.ExecuteNonQueryAsync();
        }
    }

}
