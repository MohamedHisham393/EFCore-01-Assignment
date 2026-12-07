using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_01_Assignment.Models
{
    internal class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
