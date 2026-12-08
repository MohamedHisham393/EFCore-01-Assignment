using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EF_Core_01_Assignment.Models
{
    [Table("BookCategories")]
    internal class Category
    {

        [Key]
        public int CategoryCode { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        
        [MaxLength(300)]
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
