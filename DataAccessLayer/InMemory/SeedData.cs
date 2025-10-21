using Models.Entities;
using Models.Enums;

namespace DataAccessLayer.InMemory
{
    internal static class SeedData
    {
        public static void Seed(InMemoryDb db)
        {
            // RoomTypes
            db.RoomTypes.AddRange(new[]
            {
                new RoomType { RoomTypeID = 1, RoomTypeName = "Single", TypeDescription = "Basic", TypenNote = "Basic room with single bed" },
                new RoomType { RoomTypeID = 2, RoomTypeName = "Double", TypeDescription = "Bigger room", TypenNote = "Comfortable for couples" },
                new RoomType { RoomTypeID = 3, RoomTypeName = "Family", TypeDescription = "Premium suite", TypenNote = "Best choice for family" },
            });


            // Rooms
            db.Rooms.AddRange(new[]
            {
                new Room { RoomID = 1, RoomNumber = "101", RoomDescription = "Sea view room, 2nd floor", RoomMaxCapacity = 2, RoomStatus = EntityStatus.Active, RoomPricePerDate = 50, RoomTypeID = 1 },
                new Room { RoomID = 2, RoomNumber = "102", RoomDescription = "Garden view room, 1st floor", RoomMaxCapacity = 3, RoomStatus = EntityStatus.Active, RoomPricePerDate = 70, RoomTypeID = 2 },
                new Room { RoomID = 3, RoomNumber = "201", RoomDescription = "Suite, balcony", RoomMaxCapacity = 4, RoomStatus = EntityStatus.Active, RoomPricePerDate = 120, RoomTypeID = 3 },
            });


            // Customers (bao gồm admin mô phỏng)
            db.Customers.AddRange(new[]
            {
                new Customer { CustomerID = 1, CustomerFullName = "System Admin", Telephone = "0000000000", EmailAddress = "admin@FUMiniHotelSystem.com", CustomerBirthday = new DateTime(1990,1,1), CustomerStatus = EntityStatus.Active, Password = "@@abc123@@" },
                new Customer { CustomerID = 2, CustomerFullName = "Nguyen Van A", Telephone = "0912345678", EmailAddress = "a@example.com", CustomerBirthday = new DateTime(2000,5,10), CustomerStatus = EntityStatus.Active, Password = "123456" },
                new Customer { CustomerID = 3, CustomerFullName = "Tran Thi B", Telephone = "0987654321", EmailAddress = "b@gmail.com", CustomerBirthday = new DateTime(1995,8,20), CustomerStatus = EntityStatus.Active, Password = "098765" },
            });


            // Bookings
            db.Bookings.AddRange(new[]
            {
                new Booking { BookingID = 1, CustomerID = 2, RoomID = 2, StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(2), TotalPrice = 100, Status = BookingStatus.Confirmed },
            });
        }
    }
}
