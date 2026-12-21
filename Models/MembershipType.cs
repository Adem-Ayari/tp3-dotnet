using System.ComponentModel.DataAnnotations;

namespace tp1.Models
{
  public class MembershipType
  {
    public int Id { get; set; }

    [Required(ErrorMessage = "Le nom du type d'abonnement est obligatoire.")]
    [StringLength(50, ErrorMessage = "Le nom ne doit pas dépasser 50 caractères.")]
    [Display(Name = "Type d'abonnement")]
    public string Name { get; set; } = string.Empty;

    [Range(0, 100, ErrorMessage = "La remise doit être comprise entre 0 et 100 %.")]
    [Display(Name = "Remise (%)")]
    public int DiscountPercent { get; set; }

    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
  }
}
