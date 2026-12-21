using System.ComponentModel.DataAnnotations;

namespace tp1.Models
{
  public class Customer
  {
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du client est obligatoire.")]
    [StringLength(100, ErrorMessage = "Le nom ne doit pas dépasser 100 caractères.")]
    [Display(Name = "Nom")]
    public string Name { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "L'adresse e-mail n'est pas valide.")]
    [Display(Name = "E-mail")]
    public string? Email { get; set; }

    [Display(Name = "Type d'abonnement")]
    public int MembershipTypeId { get; set; }

    public MembershipType? MembershipType { get; set; }

    public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
  }
}
