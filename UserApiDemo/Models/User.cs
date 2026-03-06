using System.ComponentModel.DataAnnotations;

namespace UserApiDemo.Models
{
    public class User
    {
        public int Id { get; set; }


    [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Range(1, 120)]
        public int Age { get; set; }
    }


}
