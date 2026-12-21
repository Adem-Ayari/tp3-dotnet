namespace tp1.Models
{
  public class Rental
  {
    public int RentalId { get; set; }
    public int MovieId { get; set; } // référence logique vers Movie (autre base) : pas de navigation
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public DateTime RentedAt { get; set; }
  }
}
