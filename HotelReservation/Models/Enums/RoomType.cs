using System.ComponentModel.DataAnnotations;

namespace HotelReservation.Models.Enums;

public enum RoomType
{
    [Display(Name = "Jednoosobowy")]
    Single,

    [Display(Name = "Dwuosobowy")]
    Double,

    [Display(Name = "Dwuosobowy z osobnymi łóżkami")]
    Twin,

    [Display(Name = "Apartament typu suite")]
    Suite,

    [Display(Name = "Apartament")]
    Apartment
}
