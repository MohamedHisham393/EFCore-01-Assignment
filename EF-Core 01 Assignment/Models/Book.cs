using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EF_Core_01_Assignment.Models
{
    internal class Book
    {
        [Key]
        public int BookCode { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; }

        [Required]
        [MaxLength(20)]
        public string ISBN { get; set; }

        [Column (TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }
        public int Pages { get; set; }
        public int PublishYear { get; set; }
        public bool InStock { get; set; }
    }
}
