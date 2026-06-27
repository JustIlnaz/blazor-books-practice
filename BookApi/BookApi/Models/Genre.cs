using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BookApi.Models
{
    public class Genre
    {
        [Key]
        public int id_Genre { get; set; }
        public string name { get; set; }
        [JsonIgnore]
        public ICollection<Books> books { get; set; }
    }
}
