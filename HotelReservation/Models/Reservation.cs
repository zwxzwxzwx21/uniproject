using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HotelReservation.Models.Enums;

namespace HotelReservation.Models;

public class Reservation : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Data zameldowania jest wymagana.")]
    [DataType(DataType.Date)]
    [Display(Name = "Zameldowanie")]
    public DateTime CheckIn { get; set; }

    [Required(ErrorMessage = "Data wymeldowania jest wymagana.")]
    [DataType(DataType.Date)]
    [Display(Name = "Wymeldowanie")]
    public DateTime CheckOut { get; set; }

    [Range(1, 10, ErrorMessage = "Liczba gości musi być z zakresu 1-10.")]
    [Display(Name = "Liczba gości")]
    public int NumberOfGuests { get; set; } = 1;

    [Display(Name = "Status")]
    public ReservationStatus Status { get; set; } = ReservationStatus.Pending;

    [Column(TypeName = "decimal(10,2)")]
    [DataType(DataType.Currency)]
    [Display(Name = "Koszt całkowity")]
    public decimal TotalPrice { get; set; }

    [Display(Name = "Utworzono")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Pokój")]
    public int RoomId { get; set; }
    public Room? Room { get; set; }

    [Display(Name = "Gość")]
    public int GuestId { get; set; }
    public Guest? Guest { get; set; }

    [NotMapped]
    public int Nights => (CheckOut.Date - CheckIn.Date).Days;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CheckOut.Date <= CheckIn.Date)
        {
            yield return new ValidationResult(
                "Data wymeldowania musi być późniejsza niż data zameldowania.",
                new[] { nameof(CheckOut) });
        }
    }
}
