using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EF_Core_01_Assignment.Models
{
    internal class Author
    {
        [Key]
        public int AuthorCode { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; }

        [Required]
        [MaxLength(100)]
        public string Email { get; set; }

        
        [MaxLength(200)]
        [Column("ShortBiography")]
        public string? Biography { get; set; }

        [Column(TypeName = "date")]       
        public DateTime DateOfBirth { get; set; }

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";
    }
}
