using System.ComponentModel.DataAnnotations;


namespace asp.net.mvc.Models
{
    public class Restaurant
    {
        public int Id { get; set; }
        [Required]
        [Display(Name = "Name of Restaurant")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Typr of Kitchen")]
        public string CuisineType { get; set; }

        [Display(Name = "Typr of Restauraunt")]
        [Range(0, 5)]
        public decimal Rating { get; set; }

        [Required]
        [Display(Name = "Time of deliver")]
        public int DeliveryTime { get; set; }

        [Display(Name = "Minimum order")]
        [DataType(DataType.Currency)]
        public int MinOrderAmount { get; set; }


        [Display(Name = "Active")]
        public bool isActive { get; set; }


        public virtual ICollection<OrderedDictionary> Orders { get; set; }
    }
}
