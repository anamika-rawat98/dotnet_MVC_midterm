using System.ComponentModel.DataAnnotations;

namespace MoviesApp.Dtos;

public class MovieReadDto
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public int ReleaseYear { get; set; }

    [Required]
    public string Genre { get; set; } = string.Empty;

    [Display(Name = "Image URL")]
    public string? ImgUrl { get; set; }
}

