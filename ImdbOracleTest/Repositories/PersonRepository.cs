using ImdbOracleTest.DTOs;
using Oracle.ManagedDataAccess.Client;
using System.Runtime.CompilerServices;

namespace ImdbOracleTest.Repositories

{
    public class PersonRepository : BaseRepository
    {


        public PersonRepository(IConfiguration config) : base(config) { }


        public void AddNewPerson(String nId, string name, int birthYear, int? deathYear)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();

                string query = @"INSERT INTO name_basics(NID,PRIMARYNAME,BIRTHYEAR,DEATHYEAR)
                                VALUES(:NID, :PRIMARYNAME, :BIRTHYEAR, :DEATHYEAR)";
                using var cmd = new OracleCommand(query, conn);
                cmd.Parameters.Add(new OracleParameter("nid", nId));
                cmd.Parameters.Add(new OracleParameter("primaryName", name));
                cmd.Parameters.Add(new OracleParameter("birthYear", birthYear));
                cmd.Parameters.Add(new OracleParameter("deathYear", (object?)deathYear ?? DBNull.Value));

                cmd.ExecuteNonQuery();
            }
            catch (OracleException ex)
            {
                throw new Exception("Veritabanı işlemlerinde hata oluştu", ex);
            }
        }

        public void AddProffesionsToPerson(string nid, List<int> proffesionIds)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                foreach (var professionId in proffesionIds)
                {
                    string query = @"INSERT INTO name_proffesions(NID,PROFID)
                                    VALUES (:NID, :PROFID)";
                    using var cmd = new OracleCommand(query, conn);
                    cmd.Parameters.Add(new OracleParameter("NID", nid));
                    cmd.Parameters.Add(new OracleParameter("PROFID", professionId));

                    cmd.ExecuteNonQuery();
                }
            }
            catch (OracleException ex)
            {
                throw new Exception("Veritabanı işlemlerinde hata oluştu", ex);
            }

        }
        public List<PersonSummaryDto> GetPersonsByProfessionId(int profId)
        {
            try
            {
                var people = new List<PersonSummaryDto>();
                using var conn = GetConnection();
                conn.Open();
                var cmd = new OracleCommand(@"SELECT *
                                FROM NAME_PROFFESIONS NP 
                                LEFT JOIN NAME_BASICS NB ON NP.NID = NB.NID
                                WHERE NP.PROFID = :profId", conn);
                cmd.Parameters.Add(new OracleParameter("profId", profId));
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    people.Add(new PersonSummaryDto
                    {
                        NId = reader["NID"].ToString(),
                        Name = reader["PRIMARYNAME"].ToString(),
                        BirthYear = Convert.ToInt32(reader["BIRTHYEAR"]),
                        DeathYear = reader["DEATHYEAR"] == DBNull.Value ? null : Convert.ToInt32(reader["DEATHYEAR"])
                    });

                }
                return people;
            }
            catch (OracleException ex)
            {
                throw new Exception("Veritabanı işlemlerinde hata oluştu", ex);
            }
        }
        public List<PersonSummaryDto> GetDirectorsByTitleId(string titleId)
        {
            var list = new List<PersonSummaryDto>();
            using var conn = GetConnection();
            conn.Open();

            var cmd = new OracleCommand(@"SELECT NB.NID, NB.PRIMARYNAME, NB.BIRTHYEAR, NB.DEATHYEAR, ND.TITLEID
                                   FROM NAME_DIRECTORS ND
                                   JOIN NAME_BASICS NB ON ND.NID = NB.NID
                                   WHERE ND.TITLEID = :titleId", conn);
            cmd.Parameters.Add(new OracleParameter("titleId", titleId));

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new PersonSummaryDto
                {
                    NId = reader["NID"].ToString(),
                    Name = reader["PRIMARYNAME"].ToString(),
                    BirthYear = Convert.ToInt32(reader["BIRTHYEAR"]),
                    DeathYear = reader["DEATHYEAR"] == DBNull.Value ? null : Convert.ToInt32(reader["DEATHYEAR"])
                });
            }

            return list;
        }
        public List<PersonSummaryDto> GetWritersByTitleId(string titleId)
        {
            var list = new List<PersonSummaryDto>();
            using var conn = GetConnection();
            conn.Open();

            var cmd = new OracleCommand(@"SELECT NB.NID, NB.PRIMARYNAME, NB.BIRTHYEAR, NB.DEATHYEAR
                                   FROM TITLE_WRITERS TW
                                   JOIN NAME_BASICS NB ON TW.NID = NB.NID
                                   WHERE TW.TITLEID = :titleId", conn);
            cmd.Parameters.Add(new OracleParameter("titleId", titleId));

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new PersonSummaryDto
                {
                    NId = reader["NID"].ToString(),
                    Name = reader["PRIMARYNAME"].ToString(),
                    BirthYear = Convert.ToInt32(reader["BIRTHYEAR"]),
                    DeathYear = reader["DEATHYEAR"] == DBNull.Value ? null : Convert.ToInt32(reader["DEATHYEAR"])
                });
            }

            return list;
        }
        public List<ActorDto> GetActorsByTitleId(string titleId)
        {
            var actors = new List<ActorDto>();
            using var conn = GetConnection();
            conn.Open();

            var cmd = new OracleCommand(@"SELECT NB.NID, NB.PRIMARYNAME, NP.CHARACTERS
                                        FROM NAME_PRINCIPALS NP
                                        JOIN NAME_BASICS NB ON NP.NID = NB.NID
                                        WHERE NP.TITLEID = :titleId AND NP.CATEGORYS = 'actor'", conn);
            cmd.Parameters.Add(new OracleParameter("titleId", titleId));

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                actors.Add(new ActorDto
                {
                    NameId = reader["NID"].ToString(),
                    Name = reader["PRIMARYNAME"].ToString(),
                    Character = reader["CHARACTERS"]?.ToString()
                });
            }

            return actors;
        }
        public List<PersonSummaryDto> GetPersonsByCharacterName(string characterName)
        {
            try
            {
                var people = new List<PersonSummaryDto>();
                using var conn = GetConnection();
                conn.Open();

                string query = @"
            SELECT DISTINCT NB.NID, NB.PRIMARYNAME, NB.BIRTHYEAR, NB.DEATHYEAR
            FROM NAME_PRINCIPALS NP
            JOIN NAME_BASICS NB ON NP.NID = NB.NID
            WHERE LOWER(NP.CHARACTERS) LIKE '%' || LOWER(:characterName) || '%'";

                using var cmd = new OracleCommand(query, conn);
                cmd.Parameters.Add(new OracleParameter("characterName", characterName));

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    people.Add(new PersonSummaryDto
                    {
                        NId = reader["NID"].ToString(),
                        Name = reader["PRIMARYNAME"].ToString(),
                        BirthYear = Convert.ToInt32(reader["BIRTHYEAR"]),
                        DeathYear = reader["DEATHYEAR"] == DBNull.Value ? null : Convert.ToInt32(reader["DEATHYEAR"])
                    });
                }

                return people;
            }
            catch (OracleException ex)
            {
                throw new Exception("Veritabanı işlemi sırasında hata oluştu.", ex);
            }
        }

        public PersonDetailDto GetPersonDetails(string nameId)
        {
            var person = new PersonDetailDto
            {
                NameId = nameId,
                Professions = new List<string>(),
                Titles = new List<TitleSummaryDto>()
            };
            using var conn = GetConnection(); // BaseRepository'den geldiğini varsayıyorum
            conn.Open();
            // İsmi çek
            using (var cmd = new OracleCommand("SELECT PRIMARYNAME FROM NAME_BASICS WHERE NID = :id", conn))
            {
                cmd.Parameters.Add(new OracleParameter("id", nameId));
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    person.Name = reader["PRIMARYNAME"].ToString();
                }
            }
            //Meslekleri  çek
            using (var cmd = new OracleCommand(@"SELECT NP.NAME
                                                FROM NPROFFESIONS NP
                                                JOIN NAME_PROFFESIONS NPS ON NP.ID = NPS.PROFID
                                                JOIN NAME_BASICS NB ON NPS.NID = NB.NID
                                                WHERE NPS.NID = :id", conn))
            {
                cmd.Parameters.Add(new OracleParameter("id", nameId));
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    person.Professions.Add(reader["NAME"].ToString());
                }
            }
            // Tüm yer aldığı yapımlar
            using (var cmd = new OracleCommand(@"
             SELECT B.TITLEID, B.PRIMARYTITLE, B.TITLETYPE, R.AVERAGERATING, R.NUMVOTES
             FROM TITLE_BASICS B
             LEFT JOIN TITLE_RATINGS R ON B.TITLEID = R.TITLEID
             JOIN NAME_PRINCIPALS NP ON B.TITLEID = NP.TITLEID
             WHERE NP.NID = :id", conn))
            {
                cmd.Parameters.Add(new OracleParameter("id", nameId));
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    person.Titles.Add(new TitleSummaryDto
                    {
                        TitleId = reader["TITLEID"].ToString(),
                        PrimaryTitle = reader["PRIMARYTITLE"].ToString(),
                        TitleType = reader["TITLETYPE"].ToString(),
                        AverageRating = reader["AVERAGERATING"] == DBNull.Value ? 0 : float.Parse(reader["AVERAGERATING"].ToString()),
                        NumVotes = reader["NUMVOTES"] == DBNull.Value ? 0 : int.Parse(reader["NUMVOTES"].ToString())
                    });
                }
            }

            return person;
        }

    }
}
