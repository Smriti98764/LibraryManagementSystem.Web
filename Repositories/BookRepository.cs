using Dapper;
using LibraryManagementSystem.Web.Models;
using LibraryManagementSystem.Web.Data;
using System.Data;

namespace LibraryManagementSystem.Web.Repositories
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllBooksAsync();
        Task<Book?> GetBookByIdAsync(int id);
        Task<int> AddBookAsync(Book book);
        Task<bool> UpdateBookAsync(Book book);
        Task<bool> DeleteBookAsync(int id);
        Task<IEnumerable<Author>> GetAllAuthorsAsync();
    }

    public class BookRepository : IBookRepository
    {
        private readonly DbConnector _db;

        public BookRepository(DbConnector db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Book>> GetAllBooksAsync()
        {
            using var conn = _db.CreateConnection();
            string sql = @"SELECT b.*, a.Name as AuthorName 
                           FROM Books b 
                           LEFT JOIN Authors a ON b.AuthorId = a.AuthorId";
            return await conn.QueryAsync<Book>(sql);
        }

        public async Task<Book?> GetBookByIdAsync(int id)
        {
            using var conn = _db.CreateConnection();
            string sql = "SELECT * FROM Books WHERE BookId = @Id";
            return await conn.QueryFirstOrDefaultAsync<Book>(sql, new { Id = id });
        }

        public async Task<int> AddBookAsync(Book book)
        {
            using var conn = _db.CreateConnection();
            string sql = @"INSERT INTO Books (Title, ISBN, AuthorId, PublishedYear, Quantity, AvailableQuantity) 
                           VALUES (@Title, @ISBN, @AuthorId, @PublishedYear, @Quantity, @AvailableQuantity);
                           SELECT CAST(SCOPE_IDENTITY() as int)";
            return await conn.ExecuteScalarAsync<int>(sql, book);
        }

        public async Task<bool> UpdateBookAsync(Book book)
        {
            using var conn = _db.CreateConnection();
            string sql = @"UPDATE Books SET Title = @Title, ISBN = @ISBN, AuthorId = @AuthorId, 
                           PublishedYear = @PublishedYear, Quantity = @Quantity, 
                           AvailableQuantity = @AvailableQuantity WHERE BookId = @BookId";
            int rows = await conn.ExecuteAsync(sql, book);
            return rows > 0;
        }

        public async Task<bool> DeleteBookAsync(int id)
        {
            using var conn = _db.CreateConnection();
            string sql = "DELETE FROM Books WHERE BookId = @Id";
            int rows = await conn.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }

        public async Task<IEnumerable<Author>> GetAllAuthorsAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<Author>("SELECT * FROM Authors");
        }
    }
}
