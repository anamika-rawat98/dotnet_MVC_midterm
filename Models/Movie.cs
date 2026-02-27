using System.ComponentModel.DataAnnotations;
namespace MoviesApp.Models
{
//Student Name - Anamika Rawat
//Student ID - 9087089
    public class Movie
    {
        //Add Model vlaidation attributes
        public int Id { get; set; }
        [Required]
        [RegularExpression(@"^[A-Z].*", ErrorMessage ="Title must start with a capital letter")]
        public string Title { get; set; }  //property can't be null, and start with capital letter

        [Display(Name="Release Year")]
        [Range(1900, 2025, ErrorMessage="Range should be between 1900 and 2025")]
        public string ReleaseYear { get; set; } // Show as Release Year in the view, and must be between 1900 and 2025

        [RegularExpression(@"^(Action|Comedy|Drama|Horror|SciFi)$", ErrorMessage = "Genre must be Action, Comedy, Drama, Horror, or SciFi.")]
        public string Genre { get; set; } // Must be one of the following values: Action, Comedy, Drama, Horror, SciFi

        [Display(Name="Image URL")]
        public string ImgUrl { get; set; } // Show as Image URL in the view
    }
}