using System.Xml.Serialization;

namespace WebAppPoliMusicV4.Models
{
    [XmlType(TypeName = "Song")]
    public class SongModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public int? Plays { get; set; }
    }
}
