using asp.net.mvc.Models;

namespace asp.net.mvc.Controllers
{
    public class Dashboardcontroller
    {





        private static List<Restaurant> Restaurants = new()
        {
            new Restaurant {Id = 1, Name = "Pizza", CuisineType = "Italian", Rating = 4.5M, DeliveryTime = 30, MinOrderAmount = 1000, isActive = true }
        };

        private static List<Courier> couriers = new()
        {
            new Courier {Id = 1, Name = "Alex", Phone = "79999999999", Status = CourierStstus.Available, Vehicle = VehicleType.Motorcycle, Rating = 4.5M, ActiveDeleveries = true }
        }
    }
}
