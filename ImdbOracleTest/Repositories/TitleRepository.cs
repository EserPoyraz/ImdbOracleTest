using ImdbOracleTest.DTOs;
using ImdbOracleTest.Models;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using System.Configuration;

namespace ImdbOracleTest.Repositories
{
    public class TitleRepository : BaseRepository
    {
       
        private readonly IServiceProvider _serviceProvider;
        public TitleRepository(IConfiguration config, IServiceProvider serviceProvider) : base(config)
        {
           
            _serviceProvider = serviceProvider;
        }
        private EpisodeRepository GetEpisodeRepository()
        {
            return _serviceProvider.GetRequiredService<EpisodeRepository>();
        }
        public List<Title> GetAllTitles()
        {
            try
            {
                var films = new List<Title>();
                using var conn = GetConnection();
                conn.Open();

                var cmd = new OracleCommand("SELECT * FROM TITLE_BASICS", conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    films.Add(new Title
                    {
                        TitleId = reader["TITLEID"].ToString(),
                        TitleType = reader["TITLETYPE"].ToString(),
                        PrimaryTitle = reader["PRIMARYTITLE"].ToString(),
                        OriginalTitle = reader["ORIGINALTITLE"].ToString(),
                        IsAdult = Convert.ToInt32(reader["ISADULT"]),
                        StartYear = Convert.ToInt32(reader["STARTYEAR"]),
                        EndYear = Convert.ToInt32(reader["ENDYEAR"]),
                        RuntimeMinutes = Convert.ToInt32(reader["RUNTIMEMINUTES"])
                    });
                }

                return films;
            }
            catch (OracleException ex)
            {
                Console.WriteLine("OracleException Detayları: " + ex.Message);
                throw new Exception("Veritabanı işlemi sırasında bir hata oluştu.", ex);
            }
        }

        public Title? GetTitleById(string id)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();

                string query = "SELECT * FROM TITLE_BASICS WHERE TITLEID = :id";
                var cmd = new OracleCommand(query, conn);
                cmd.Parameters.Add(new OracleParameter("id", id));

                var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Title
                    {
                        TitleId = reader["TITLEID"].ToString(),
                        TitleType = reader["TITLETYPE"].ToString(),
                        PrimaryTitle = reader["PRIMARYTITLE"].ToString(),
                        OriginalTitle = reader["ORIGINALTITLE"].ToString(),
                        IsAdult = Convert.ToInt32(reader["ISADULT"]),
                        StartYear = Convert.ToInt32(reader["STARTYEAR"]),
                        EndYear = Convert.ToInt32(reader["ENDYEAR"]),
                        RuntimeMinutes = Convert.ToInt32(reader["RUNTIMEMINUTES"])
                    };
                }

                return null;
            }
            catch (OracleException ex)
            {
                throw new Exception("Veritabanı işlemi sırasında bir hata oluştu.", ex);
            }
        }

        public void AddTitle(Title title)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();

                string query = @"INSERT INTO TITLE_BASICS 
                    (TITLEID, TITLETYPE, PRIMARYTITLE, ORIGINALTITLE, ISADULT, STARTYEAR, ENDYEAR, RUNTIMEMINUTES)
                    VALUES (:titleId, :titleType, :primaryTitle, :originalTitle, :isAdult, :startYear, :endYear, :runtimeMinutes)";

                var cmd = new OracleCommand(query, conn);
                cmd.Parameters.Add(new OracleParameter("titleId", title.TitleId));
                cmd.Parameters.Add(new OracleParameter("titleType", title.TitleType));
                cmd.Parameters.Add(new OracleParameter("primaryTitle", title.PrimaryTitle));
                cmd.Parameters.Add(new OracleParameter("originalTitle", title.OriginalTitle));
                cmd.Parameters.Add(new OracleParameter("isAdult", title.IsAdult));
                cmd.Parameters.Add(new OracleParameter("startYear", title.StartYear));
                cmd.Parameters.Add(new OracleParameter("endYear", title.EndYear));
                cmd.Parameters.Add(new OracleParameter("runtimeMinutes", title.RuntimeMinutes));

                cmd.ExecuteNonQuery();
            }
            catch (OracleException ex)
            {
                // Hatanın loglanması veya tekrar fırlatılması
                // örn: loglama servisine gönderilebilir
                throw new Exception("Veritabanı işlemi sırasında bir hata oluştu.", ex);
            }
        }

        public void UpdateTitle(Title title)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();

                string query = @"UPDATE title_basics
                     SET titleType = :titleType,
                         primaryTitle = :primaryTitle,
                         originalTitle = :originalTitle,
                         isAdult = :isAdult,
                         startYear = :startYear,
                         endYear = :endYear,
                         runtimeMinutes = :runtimeMinutes
                     WHERE titleId = :titleId";

                using var command = new OracleCommand(query, conn);
                command.Parameters.Add(new OracleParameter("titleType", title.TitleType));
                command.Parameters.Add(new OracleParameter("primaryTitle", title.PrimaryTitle));
                command.Parameters.Add(new OracleParameter("originalTitle", title.OriginalTitle));
                command.Parameters.Add(new OracleParameter("isAdult", title.IsAdult));
                command.Parameters.Add(new OracleParameter("startYear", title.StartYear));
                command.Parameters.Add(new OracleParameter("endYear", title.EndYear));
                command.Parameters.Add(new OracleParameter("runtimeMinutes", title.RuntimeMinutes));
                command.Parameters.Add(new OracleParameter("titleId", title.TitleId));

                command.ExecuteNonQuery();
            }
            catch (OracleException ex)
            {
                throw new Exception("Veritabanı işlemi sırasında bir hata oluştu.", ex);
            }
        }

        public void DeleteTitle(string id)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();

                string query = "DELETE FROM TITLE_BASICS WHERE TITLEID = :id";
                var cmd = new OracleCommand(query, conn);
                cmd.Parameters.Add(new OracleParameter("id", id));

                cmd.ExecuteNonQuery();
            }
            catch (OracleException ex)
            {
                throw new Exception("Veritabanı işlemi sırasında bir hata oluştu.", ex);
            }
        }

        public TitleDetailDto? GetTitleDetailsById(string id)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();

                var query = @"
                SELECT tb.TITLEID, tb.PRIMARYTITLE, tb.ORIGINALTITLE,tb.TITLETYPE,
                tb.ISADULT,tb.STARTYEAR, tb.ENDYEAR, tb.RUNTIMEMINUTES, tr.AVERAGERATING,
                tr.NUMVOTES
                FROM TITLE_BASICS tb
                LEFT JOIN TITLE_RATINGS tr ON tb.TITLEID = tr.TITLEID
                WHERE tb.TITLEID = :id";

                using var cmd = new OracleCommand(query, conn);
                cmd.Parameters.Add(new OracleParameter("id", id));

                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return null;
                var dto = new TitleDetailDto
                {
                    TitleId = reader["TITLEID"].ToString(),
                    PrimaryTitle = reader["PRIMARYTITLE"].ToString(),
                    OriginalTitle = reader["ORIGINALTITLE"].ToString(),
                    TitleType = reader["TITLETYPE"].ToString(),
                    IsAdult = Convert.ToInt32(reader["ISADULT"]),
                    StartYear = Convert.ToInt32(reader["STARTYEAR"]),
                    EndYear = Convert.ToInt32(reader["ENDYEAR"]),
                    RuntimeMinutes = Convert.ToInt32(reader["RUNTIMEMINUTES"]),
                    Rating = reader["AVERAGERATING"] == DBNull.Value ? null : (float?)Convert.ToSingle(reader["AVERAGERATING"]),
                    NumVotes = reader["NUMVOTES"] == DBNull.Value ? null : (int?)Convert.ToInt32(reader["NUMVOTES"]),
                    Genres = new List<string>(),
                    Directors = new List<string>(),
                    Writers = new List<string>(),
                    Episodes = null
                };
                // Eğer dizi ise, bölümleri getir
                if (dto.TitleType == "tvseries")
                {
                    var episodeRepo = _serviceProvider.GetRequiredService<EpisodeRepository>();
                    dto.Episodes = episodeRepo.GetEpisodesByParentTitleId(id);
                }
                // Genres
                var genreCmd = new OracleCommand(@"
                SELECT g.NAME
                FROM TITLE_GENRES tg
                JOIN GENRES g ON tg.GENREID = g.ID
                WHERE tg.TITLEID = :id", conn);
                genreCmd.Parameters.Add(new OracleParameter("id", id));
                using var genreReader = genreCmd.ExecuteReader();
                while (genreReader.Read())
                    dto.Genres.Add(genreReader.GetString(0));

                // Directors
                var directorCmd = new OracleCommand(@"
                SELECT nb.PRIMARYNAME
                FROM NAME_DIRECTORS nd
                JOIN NAME_BASICS nb ON nd.NID = nb.NID
                WHERE nd.TITLEID = :id", conn);
                directorCmd.Parameters.Add(new OracleParameter("id", id));
                using var dirReader = directorCmd.ExecuteReader();
                while (dirReader.Read())
                    dto.Directors.Add(dirReader.GetString(0));

                // Writers
                var writerCmd = new OracleCommand(@"
                SELECT nb.PRIMARYNAME
                FROM TITLE_WRITERS nw
                JOIN NAME_BASICS nb ON nw.NID = nb.NID
                WHERE nw.TITLEID = :id", conn);
                writerCmd.Parameters.Add(new OracleParameter("id", id));
                using var writerReader = writerCmd.ExecuteReader();
                while (writerReader.Read())
                    dto.Writers.Add(writerReader.GetString(0));
               
                dto.Actors = GetActorsByTitleId(conn, id);
                //Ratings
                var ratingData = GetRatingByTitleId(id);
                if (ratingData.HasValue)
                {
                    dto.Rating = (float?)ratingData.Value.Rating;
                    dto.NumVotes = ratingData.Value.NumVotes;
                }

                return dto;
            }
                catch (OracleException ex)
            {
                throw new Exception("Veritabanı işlemi sırasında bir hata oluştu.", ex);
            }
        }
        private List<ActorDto> GetActorsByTitleId(OracleConnection conn, string titleId)
        {
            try
            {
                var actors = new List<ActorDto>();
                string query = @"
                SELECT nb.NID,nb.primaryName, np.characters
                FROM NAME_PRINCIPALS np
                JOIN NAME_BASICS nb ON np.NID = nb.NID
                WHERE np.TITLEID = :titleId AND np.CATEGORYS = 'actor'";

                using var cmd = new OracleCommand(query, conn);
                cmd.Parameters.Add(new OracleParameter("titleId", titleId));
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    actors.Add(new ActorDto
                    {
                        NameId = reader["NID"].ToString(),
                        Name = reader["primaryName"].ToString(),
                        Character = reader["characters"]?.ToString()
                    });
                }
                
                return actors;
            
            }catch (OracleException ex) {
                throw new Exception("Veritabanı ilemi sırasında bir hata oluştu", ex);
            }
            
        }

        public (double Rating, int NumVotes)? GetRatingByTitleId(string titleId)
        {
            using var conn = GetConnection();
            conn.Open();

            var cmd = new OracleCommand("SELECT AVERAGERATING, NUMVOTES FROM TITLE_RATINGS WHERE TITLEID = :titleId", conn);
            cmd.Parameters.Add(new OracleParameter("titleId", titleId));

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                double rating = Convert.ToDouble(reader["AVERAGERATING"]);
                int numVotes = Convert.ToInt32(reader["NUMVOTES"]);
                return (rating, numVotes);
            }

            return null;
        }

        public List<TitleSummaryDto> GetTopRatedTitles(float minRating = 7.5f)
        {
            try
            {
                var titles = new List<TitleSummaryDto>();
                using var conn = GetConnection();
                conn.Open();

                string query = @"
            SELECT B.TITLEID, B.PRIMARYTITLE, B.TITLETYPE, R.AVERAGERATING, R.NUMVOTES
            FROM TITLE_BASICS B
            JOIN TITLE_RATINGS R ON B.TITLEID = R.TITLEID
            WHERE R.AVERAGERATING >= :minRating
            ORDER BY R.AVERAGERATING DESC, R.NUMVOTES DESC";

                using var cmd = new OracleCommand(query, conn);
                cmd.Parameters.Add(new OracleParameter("minRating", OracleDbType.Double) { Value = minRating });

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    titles.Add(new TitleSummaryDto
                    {
                        TitleId = reader["TITLEID"].ToString(),
                        PrimaryTitle = reader["PRIMARYTITLE"].ToString(),
                        TitleType = reader["TITLETYPE"].ToString(),
                        AverageRating = float.Parse(reader["AVERAGERATING"].ToString()),
                        NumVotes = int.Parse(reader["NUMVOTES"].ToString())
                    });
                }

                return titles;
            }
            catch (OracleException ex)
            {
                throw new Exception("Veritabanı işlemi sırasında hata oluştu.", ex);
            }
        }
        public List<TitleSummaryDto> GetTitlesByGenreName(string genreName)
        {
            try
            {
                var results = new List<TitleSummaryDto>();
                using var conn = GetConnection();
                conn.Open();

                string query = @"
            SELECT B.TITLEID, B.PRIMARYTITLE, B.TITLETYPE, R.AVERAGERATING, R.NUMVOTES
            FROM TITLE_GENRES TG
            JOIN GENRES G ON TG.GENREID = G.ID
            JOIN TITLE_BASICS B ON TG.TITLEID = B.TITLEID
            LEFT JOIN TITLE_RATINGS R ON B.TITLEID = R.TITLEID
            WHERE LOWER(G.NAME) = LOWER(:genreName)
            ORDER BY R.AVERAGERATING DESC NULLS LAST, R.NUMVOTES DESC NULLS LAST";

                using var cmd = new OracleCommand(query, conn);
                cmd.Parameters.Add(new OracleParameter("genreName", genreName));

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    results.Add(new TitleSummaryDto
                    {
                        TitleId = reader["TITLEID"].ToString(),
                        PrimaryTitle = reader["PRIMARYTITLE"].ToString(),
                        TitleType = reader["TITLETYPE"].ToString(),
                        AverageRating = reader["AVERAGERATING"] == DBNull.Value ? 0 : float.Parse(reader["AVERAGERATING"].ToString()),
                        NumVotes = reader["NUMVOTES"] == DBNull.Value ? 0 : int.Parse(reader["NUMVOTES"].ToString())
                    });
                }

                return results;
            }
            catch (OracleException ex)
            {
                throw new Exception("Genre'a göre içerik getirilirken veritabanı hatası oluştu.", ex);
            }
        }

    }
}
