using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class WebServiceSong : WebService
    {
        private const string SelectSongs =
            "SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS FROM dbo.TBL_SONG ORDER BY ID_SONG";

        [WebMethod]
        public DataSet ReadDataSet()
        {
            var songs = new DataSet();
            using (var connection = CreateConnection())
            using (var adapter = new SqlDataAdapter(SelectSongs, connection))
            {
                adapter.Fill(songs, "TBL_SONG");
            }
            return songs;
        }

        [WebMethod]
        public List<Song> Read()
        {
            var songs = new List<Song>();
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(SelectSongs, connection))
            {
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        songs.Add(new Song
                        {
                            Id = reader.GetInt32(0),
                            Name = reader.GetString(1),
                            Path = reader.GetString(2),
                            Plays = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3)
                        });
                    }
                }
            }
            return songs;
        }

        [WebMethod]
        public int Create(string name, string path)
        {
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(
                "INSERT INTO dbo.TBL_SONG (SONG_NAME, SONG_PATH) VALUES (@SONG_NAME, @SONG_PATH)", connection))
            {
                AddSongParameters(command, name, path);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        [WebMethod]
        public int Update(int idSong, string name, string path)
        {
            using (var connection = CreateConnection())
            using (var command = new SqlCommand(
                "UPDATE dbo.TBL_SONG SET SONG_NAME = @SONG_NAME, SONG_PATH = @SONG_PATH WHERE ID_SONG = @ID_SONG",
                connection))
            {
                AddSongParameters(command, name, path);
                command.Parameters.Add("@ID_SONG", SqlDbType.Int).Value = idSong;
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        [WebMethod]
        public int Delete(int idSong)
        {
            using (var connection = CreateConnection())
            using (var command = new SqlCommand("DELETE FROM dbo.TBL_SONG WHERE ID_SONG = @ID_SONG", connection))
            {
                command.Parameters.Add("@ID_SONG", SqlDbType.Int).Value = idSong;
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        private static SqlConnection CreateConnection()
        {
            return new SqlConnection(
                ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString);
        }

        private static void AddSongParameters(SqlCommand command, string name, string path)
        {
            command.Parameters.Add("@SONG_NAME", SqlDbType.VarChar, 50).Value = name;
            command.Parameters.Add("@SONG_PATH", SqlDbType.VarChar, 255).Value = path;
        }
    }
}
