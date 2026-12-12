# System rezerwacji hoteli

Aplikacja ASP.NET Core MVC (.NET 7) z Entity Framework Core i bazą SQLite.

## Wymagania
- .NET SDK 7.0

## Uruchomienie
```
cd HotelReservation
dotnet run
```
Baza `app.db` tworzy się automatycznie przy pierwszym starcie (migracje + dane przykładowe).

## Konfiguracja
Łańcuch połączenia w `HotelReservation/appsettings.json`:
```
"DefaultConnection": "DataSource=app.db;Cache=Shared"
```

## Użytkownicy testowi
| Rola  | E-mail          | Hasło      |
|-------|-----------------|------------|
| Admin | admin@hotel.pl  | Admin123!  |
| User  | user@hotel.pl   | User123!   |

## Model danych
- **Hotel** – hotel (nazwa, miasto, adres, gwiazdki)
- **Room** – pokój należący do hotelu
- **Guest** – gość składający rezerwacje
- **Reservation** – rezerwacja pokoju przez gościa
