using Oracle.ManagedDataAccess.Client;
using ImdbOracleTest.Models;
namespace ImdbOracleTest.Repositories
{
    public class ProfessionRepository : BaseRepository
    {
       
        public ProfessionRepository(IConfiguration config) : base(config){ }
       

        private OracleConnection GetConnection()
        {
            return new OracleConnection(_config.GetConnectionString("OracleDb"));
        }
        public List<Profession> GetAllProfessions()
        {
            try
            {
                var professions = new List<Profession>();
                using var conn = GetConnection();
                conn.Open();
                var query = "SELECT ID, NAME FROM NPROFFESIONS";
                using var cmd = new OracleCommand(query, conn);
                using var reader = cmd.ExecuteReader();

                while(reader.Read())
                {
                    professions.Add(new Profession
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        Name = reader["NAME"].ToString()
                    });
                }
                return professions;
            }
            catch (OracleException ex)
            {
                throw new Exception("Veritabanı işlemlerinde hata oluştu", ex);
            }
        }
        // 2. Yeni meslek ekle (eğer ihtiyaç olursa)
        public void AddProfession(string name)
        {
            try { 
            using var conn = GetConnection();
            conn.Open();

            var query = "INSERT INTO NPROFFESIONS (NAME) VALUES (:name)";
            using var cmd = new OracleCommand(query, conn);
            cmd.Parameters.Add(new OracleParameter("name", name));

            cmd.ExecuteNonQuery();
            }
            catch (OracleException ex)
            {
                throw new Exception("Veritabanı işlemlerinde hata oluştu", ex);
            }
        }

    }
}


