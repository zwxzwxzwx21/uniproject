using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HotelReservation.Models.Enums;

namespace HotelReservation.Models;

public class Room
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Numer pokoju jest wymagany.")]
    [StringLength(10)]
    [Display(Name = "Numer pokoju")]
    public string Number { get; set; } = string.Empty;

    [Display(Name = "Typ pokoju")]
    public RoomType Type { get; set; }

    [Range(1, 10, ErrorMessage = "Pojemność musi być z zakresu 1-10 osób.")]
    [Display(Name = "Liczba osób")]
    public int Capacity { get; set; }

    [Range(typeof(decimal), "1", "100000", ErrorMessage = "Cena musi być większa od zera.")]
    [Column(TypeName = "decimal(10,2)")]
    [DataType(DataType.Currency)]
    [Display(Name = "Cena za noc")]
    public decimal PricePerNight { get; set; }

    [Display(Name = "Hotel")]
    public int HotelId { get; set; }
    public Hotel? Hotel { get; set; }

    public ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
