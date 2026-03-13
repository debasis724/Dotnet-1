using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MoviesAppServer.Models
{
    [Table("Movie")]
    public class Movie
    {
        [Key]
        public int MId { get; set; }
        public string MName { get; set; }
        public List<string> StarCast { get; set; }
        public string Producer { get; set; }
        public string Director { get; set; }
        public DateOnly ReleaseDate { get; set; }
    }
}
