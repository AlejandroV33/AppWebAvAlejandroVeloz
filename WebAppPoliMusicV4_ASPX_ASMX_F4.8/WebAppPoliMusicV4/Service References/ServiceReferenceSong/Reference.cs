using System.Data;
using System.ServiceModel;
using System.Xml.Serialization;

namespace WebAppPoliMusicV4.ServiceReferenceSong
{
    [XmlType(Namespace = "http://tempuri.org/")]
    public class Song
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }

        [XmlElement(IsNullable = true)]
        public int? Plays { get; set; }
    }

    [ServiceContract(Namespace = "http://tempuri.org/")]
    [XmlSerializerFormat]
    public interface WebServiceSongSoap
    {
        [OperationContract(Action = "http://tempuri.org/ReadDataSet", ReplyAction = "*")]
        DataSet ReadDataSet();

        [OperationContract(Action = "http://tempuri.org/Read", ReplyAction = "*")]
        Song[] Read();

        [OperationContract(Action = "http://tempuri.org/Create", ReplyAction = "*")]
        int Create(string name, string path);

        [OperationContract(Action = "http://tempuri.org/Update", ReplyAction = "*")]
        int Update(int idSong, string name, string path);

        [OperationContract(Action = "http://tempuri.org/Delete", ReplyAction = "*")]
        int Delete(int idSong);
    }

    public class WebServiceSongSoapClient : ClientBase<WebServiceSongSoap>, WebServiceSongSoap
    {
        public DataSet ReadDataSet()
        {
            return Channel.ReadDataSet();
        }

        public Song[] Read()
        {
            return Channel.Read();
        }

        public int Create(string name, string path)
        {
            return Channel.Create(name, path);
        }

        public int Update(int idSong, string name, string path)
        {
            return Channel.Update(idSong, name, path);
        }

        public int Delete(int idSong)
        {
            return Channel.Delete(idSong);
        }
    }
}
