using System.ComponentModel.DataAnnotations;

namespace Mergance.Models
{
    public class AppUser
    {
        public int Id { get; set; }

    [Required]
        public string Username { get; set; }

        [Required]
        public string PasswordHash { get; set; }
    }

}
