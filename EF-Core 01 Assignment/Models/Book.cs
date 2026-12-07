using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Core_01_Assignment.Models
{
    internal class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public decimal Price { get; set; }
        public int Pages { get; set; }
        public int PublishYear { get; set; }
        public bool InStock { get; set; }
    }
}
