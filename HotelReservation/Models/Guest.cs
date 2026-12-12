using System.ComponentModel.DataAnnotations;

namespace HotelReservation.Models;

public class Guest
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Imię jest wymagane.")]
    [StringLength(50)]
    [Display(Name = "Imię")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nazwisko jest wymagane.")]
    [StringLength(50)]
    [Display(Name = "Nazwisko")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adres e-mail jest wymagany.")]
    [EmailAddress(ErrorMessage = "Niepoprawny adres e-mail.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Niepoprawny numer telefonu.")]
    [Display(Name = "Telefon")]
    public string? PhoneNumber { get; set; }

    public string? UserId { get; set; }

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();

    [Display(Name = "Gość")]
    public string FullName => $"{FirstName} {LastName}";
}
