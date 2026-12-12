using System.ComponentModel.DataAnnotations;

namespace HotelReservation.Models.Enums;

public enum ReservationStatus
{
    [Display(Name = "Oczekująca")]
    Pending,

    [Display(Name = "Potwierdzona")]
    Confirmed,

    [Display(Name = "Anulowana")]
    Cancelled,

    [Display(Name = "Zakończona")]
    Completed
}
