using System.ComponentModel.DataAnnotations;

namespace SimpleWebApi.Models;

public class Login
{
    [Required(ErrorMessage = $"{nameof(Username)} is required.")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = $"{nameof(Username)} must be between 4 and 100 characters.")]
    public string Username { get; set; }

    [Required(ErrorMessage = $"{nameof(Password)} is required.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = $"{nameof(Password)} must be between 6 and 100 characters.")]
    public string Password { get; set; }
}
