using System.ComponentModel.DataAnnotations;

namespace tp1.Models
{
  public class Movie
  {
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du film est obligatoire.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Le nom du film doit contenir entre 2 et 100 caractères.")]
    [Display(Name = "Titre")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Veuillez sélectionner un genre.")]
    [Display(Name = "Genre")]
    public int GenreId { get; set; }

    public Genre? Genre { get; set; }

    [Display(Name = "Disponible")]
    public bool IsAvailable { get; set; } = true;
  }
}
