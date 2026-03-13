using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FullStackProject.Models
{
    [Table("Passport")]
    public class Passport
    {
        [Key]
        public int PPid { get; set; }
        [Required]
        [StringLength(50)]
        public string PPHolderName { get; set; }
        [Required]
        [StringLength(10)]
        public string PPNumbeer { get; set; }
        [Required]
        [StringLength(5)]
        public string PPExpiry { get; set; }
        [Required]
        [StringLength(6)]
        public string PPOCode { get; set; }
    }
}
