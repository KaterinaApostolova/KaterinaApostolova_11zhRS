using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BooksApp.Data.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required,MaxLength(20)]
        public string BookName { get; set; }

        [MaxLength(20)]
        public string Author { get; set; }

        [MaxLength(20)]
        public string Publisher { get; set; }

        public Genre Genre { get; set; }
    }
}
