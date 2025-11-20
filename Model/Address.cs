using System.ComponentModel.DataAnnotations;

namespace BlazingPizza.Model
{
    public class Address
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string? Name { get; set; }

        [Required, StringLength(100)]
        public string? Line1 { get; set; }

        [StringLength(100)]
        public string? Line2 { get; set; }

        [Required, StringLength(50)]
        public string? City { get; set; }

        [Required, StringLength(50)]
        public string? Region { get; set; }

        [Required, StringLength(20)]
        public string? PostalCode { get; set; }
    }
}
