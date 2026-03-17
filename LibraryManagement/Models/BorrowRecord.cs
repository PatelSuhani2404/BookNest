using System;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class BorrowRecord
    {
        public int Id { get; set; }

        public int BookId { get; set; }

        public string UserId { get; set; }

        public DateTime BorrowDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public Book Book { get; set; }
    }
}