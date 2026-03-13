namespace WebAppDapperEx.Models
{
    public class Team
    {
        public int Id { get; set; }
        public string TName { get; set; }
        public string TSlogan { get; set; }
        public List<Player> Players { get; set; } = new List<Player>();
    }
}
