using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ConAppEfCodeFirst.Models
{
    [Table("Player")]
    public class Player
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string  Name { get; set; }
        public double Avg { get; set; }
        [Required]
        public string  Team { get; set; }
    }
}
