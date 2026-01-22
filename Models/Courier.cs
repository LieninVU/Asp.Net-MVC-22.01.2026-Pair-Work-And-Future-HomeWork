using System.ComponentModel.DataAnnotations;

namespace asp.net.mvc.Models
{
    public enum CourierStstus
    {
        Available,
        Busy,
        Offline
    }

    public enum VehicleType
    {
        Bicycle,
        Scrooter,
        Car,
        Motorcycle
    }

    public class Courier
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Courier name")]
        public string Name { get; set; }

        [Required]
        [Phone]
        [Display(Name = "Phone")]
        public string Phone { get; set; }

        [Display(Name = "Status of Coirier")]
        public CourierStstus Status { get; set; }

        [Display(Name = "Type of Vehicle")]
        public VehicleType Vehicle {get; set;}

        [Display(Name = "Current Width")]
        public double? CurrentLatidude { get; set; }


        [Display(Name = "Current Height")]
        public double? CurrentLonidude { get;set; }


        [Display(Name = "Rating")]
        [Range(0, 5)]
        public decimal Rating { get; set; }

        [Display(Name = "Count of Deliver")]
        public bool ActiveDeleveries { get; set; }
    }
}
