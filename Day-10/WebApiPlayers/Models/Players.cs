using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApiPlayers.Models
{
    [Table("Players")]
    public class Players
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; }
        [Required]
        [StringLength(10)]
        public string Team { get; set; }
        public DateOnly Dob { get; set; }
        public double MatchFee { get; set; }
    }
}
