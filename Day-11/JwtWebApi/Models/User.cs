using System.ComponentModel.DataAnnotations;

namespace JwtWebApi.Models
{
    public class User
    {
        [Required(ErrorMessage ="UserName is Reuqired")]
        public string UserName { get; set; }
        [Required(ErrorMessage = "Password is Reuqired")]
        public string UserPwd { get; set; }
    }
}
