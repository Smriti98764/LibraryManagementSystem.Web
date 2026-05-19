namespace LibraryManagementSystem.Web.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // 'Admin' or 'Member'
        public DateTime CreatedAt { get; set; }
    }

    public class Author
    {
        public int AuthorId { get; set; }
        public string Name { get; set; }
    }

    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public int AuthorId { get; set; }
        public string AuthorName { get; set; } // Joined field
        public int PublishedYear { get; set; }
        public int Quantity { get; set; }
        public int AvailableQuantity { get; set; }
    }

    public class Loan
    {
        public int LoanId { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; } // Joined field
        public int UserId { get; set; }
        public string UserName { get; set; } // Joined field
        public DateTime LoanDate { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public string Status { get; set; } // 'Borrowed', 'Returned'
    }
}
