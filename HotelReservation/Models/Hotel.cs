using System.ComponentModel.DataAnnotations;

namespace HotelReservation.Models;

public class Hotel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nazwa hotelu jest wymagana.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Nazwa musi mieć od 2 do 100 znaków.")]
    [Display(Name = "Nazwa")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Miasto jest wymagane.")]
    [StringLength(60)]
    [Display(Name = "Miasto")]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "Adres jest wymagany.")]
    [StringLength(200)]
    [Display(Name = "Adres")]
    public string Address { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Liczba gwiazdek musi być z zakresu 1-5.")]
    [Display(Name = "Gwiazdki")]
    public int Stars { get; set; }

    [StringLength(2000)]
    [Display(Name = "Opis")]
    public string? Description { get; set; }

    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
