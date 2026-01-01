using System.ComponentModel.DataAnnotations;

namespace talapat.apis.DTos
{
    public class logindto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
