using ImdbOracleTest.DTOs;
using ImdbOracleTest.Models;
using Oracle.ManagedDataAccess.Client;

namespace ImdbOracleTest.Repositories
{
    public class EpisodeRepository : BaseRepository
    {
        private readonly IServiceProvider _serviceProvider;

        public EpisodeRepository(IConfiguration config, IServiceProvider serviceProvider): base(config)
        {
            _serviceProvider = serviceProvider;
        }

        private TitleRepository GetTitleRepository()
        {
            return _serviceProvider.GetRequiredService<TitleRepository>();
        }

        public List<EpisodeDto> GetEpisodesByParentTitleId(string parentId)
        {
            try
            {
                var episodes = new List<EpisodeDto>();
                using var conn = GetConnection();
                conn.Open();

                string query = @"
                    SELECT E.TITLEID, C.PRIMARYTITLE, E.SEASONNUMBER, E.EPISODENUMBER, C.RUNTIMEMINUTES, E.PARENTTITLEID, P.PRIMARYTITLE AS PARENTTITLE
                    FROM TITLE_EPISODE E
                    JOIN TITLE_BASICS C ON E.TITLEID = C.TITLEID
                    JOIN TITLE_BASICS P ON E.PARENTTITLEID = P.TITLEID
                    WHERE E.PARENTTITLEID = :parentId
                    ORDER BY E.SEASONNUMBER, E.EPISODENUMBER";

                using var cmd = new OracleCommand(query, conn);
                cmd.Parameters.Add(new OracleParameter("parentId", parentId));

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    episodes.Add(new EpisodeDto
                    {
                        TitleId = reader["TITLEID"].ToString(),
                        PrimaryTitle = reader["PRIMARYTITLE"].ToString(),
                        SeasonNumber = Convert.ToInt32(reader["SEASONNUMBER"]),
                        EpisodeNumber = Convert.ToInt32(reader["EPISODENUMBER"]),
                        RuntimeMinutes = Convert.ToInt32(reader["RUNTIMEMINUTES"]),
                        ParentTitleId = reader["PARENTTITLEID"].ToString(),
                        ParentPrimaryTitle = reader["PARENTTITLE"].ToString()
                    });
                }

                return episodes;
            }
            catch (OracleException ex)
            {
                throw new Exception("Veritabanı işlemi sırasında hata oluştu", ex);
            }
        }
        public void AddEpisode(AddEpisodeRequestDto dto)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();

                //1. Parent title kontrolü
                var parentTitle = GetTitleRepository().GetTitleById(dto.ParentTitleId);
                if(parentTitle == null)
                {
                    throw new Exception("Belirtilen dizi (parent title) veritabanında bulunamadı.");
                }

                string queryBasics = @"INSERT INTO TITLE_BASICS 
        (TITLEID, TITLETYPE, PRIMARYTITLE, ORIGINALTITLE, ISADULT, STARTYEAR, ENDYEAR, RUNTIMEMINUTES)
         VALUES (:titleId, 'tvepisode', :primaryTitle, :primaryTitle, :isAdlut, :startYear, :endYear, :runtime)";

                using var insertCmd = new OracleCommand(queryBasics, conn);
                insertCmd.Parameters.Add(new OracleParameter("titleId", dto.TitleId));
                insertCmd.Parameters.Add(new OracleParameter("primaryTitle", dto.PrimaryTitle));
                insertCmd.Parameters.Add(new OracleParameter("originalTitle", dto.PrimaryTitle)); // aynı
                insertCmd.Parameters.Add(new OracleParameter("isAdult", parentTitle.IsAdult));
                insertCmd.Parameters.Add(new OracleParameter("startYear", parentTitle.StartYear));
                insertCmd.Parameters.Add(new OracleParameter("endYear", parentTitle.EndYear));
                insertCmd.Parameters.Add(new OracleParameter("runtime", dto.RuntimeMinutes));
                insertCmd.ExecuteNonQuery();

                string queryEpisode = @"INSERT INTO TITLE_EPISODE 
            (TITLEID, PARENTTITLEID, SEASONNUMBER, EPISODENUMBER)
            VALUES (:titleId, :parentId, :season, :episode)";

                using var cmd2 = new OracleCommand(queryEpisode, conn);
                cmd2.Parameters.Add(new OracleParameter("titleId", dto.TitleId));
                cmd2.Parameters.Add(new OracleParameter("parentId", dto.ParentTitleId));
                cmd2.Parameters.Add(new OracleParameter("season", dto.SeasonNumber));
                cmd2.Parameters.Add(new OracleParameter("episode", dto.EpisodeNumber));
                cmd2.ExecuteNonQuery();
            }
            catch (OracleException ex)
            {
                throw new Exception("Veritabanı işlemi sırasında hata oluştu.", ex);
            }
        }
    }
}
