using System;
using System.ComponentModel.DataAnnotations;

namespace HW4.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; }

        [StringLength(100)]
        public string Author { get; set; }

        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [DataType(DataType.Date)]
        public DateTime PublishDate { get; set; }

        [StringLength(50)]
        public string Genre { get; set; }
    }
}
