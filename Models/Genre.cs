using System.ComponentModel.DataAnnotations;

namespace tp1.Models
{
  public class Genre
  {
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du genre est obligatoire.")]
    [StringLength(50, ErrorMessage = "Le nom du genre ne doit pas dépasser 50 caractères.")]
    [Display(Name = "Nom")]
    public string Name { get; set; } = string.Empty;

    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
  }
}
