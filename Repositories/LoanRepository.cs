using Dapper;
using LibraryManagementSystem.Web.Models;
using LibraryManagementSystem.Web.Data;

namespace LibraryManagementSystem.Web.Repositories
{
    public interface ILoanRepository
    {
        Task<IEnumerable<Loan>> GetAllLoansAsync();
        Task<int> CreateLoanAsync(Loan loan);
        Task<bool> ReturnBookAsync(int loanId);
        Task<dynamic> GetDashboardStatsAsync();
    }

    public class LoanRepository : ILoanRepository
    {
        private readonly DbConnector _db;

        public LoanRepository(DbConnector db)
        {
            _db = db;
        }

        public async Task<IEnumerable<Loan>> GetAllLoansAsync()
        {
            using var conn = _db.CreateConnection();
            string sql = @"SELECT l.*, b.Title as BookTitle, u.Name as UserName 
                           FROM Loans l 
                           JOIN Books b ON l.BookId = b.BookId 
                           JOIN Users u ON l.UserId = u.UserId";
            return await conn.QueryAsync<Loan>(sql);
        }

        public async Task<int> CreateLoanAsync(Loan loan)
        {
            using var conn = _db.CreateConnection();
            string sql = @"INSERT INTO Loans (BookId, UserId, DueDate, Status) 
                           VALUES (@BookId, @UserId, @DueDate, 'Borrowed');
                           UPDATE Books SET AvailableQuantity = AvailableQuantity - 1 WHERE BookId = @BookId;
                           SELECT CAST(SCOPE_IDENTITY() as int)";
            return await conn.ExecuteScalarAsync<int>(sql, loan);
        }

        public async Task<bool> ReturnBookAsync(int loanId)
        {
            using var conn = _db.CreateConnection();
            string sql = @"UPDATE Loans SET ReturnDate = GETDATE(), Status = 'Returned' WHERE LoanId = @LoanId;
                           UPDATE Books SET AvailableQuantity = AvailableQuantity + 1 
                           WHERE BookId = (SELECT BookId FROM Loans WHERE LoanId = @LoanId)";
            int rows = await conn.ExecuteAsync(sql, new { LoanId = loanId });
            return rows > 0;
        }

        public async Task<dynamic> GetDashboardStatsAsync()
        {
            using var conn = _db.CreateConnection();
            string sql = @"SELECT 
                            (SELECT COUNT(*) FROM Books) as TotalBooks,
                            (SELECT COUNT(*) FROM Users WHERE Role = 'Member') as TotalMembers,
                            (SELECT COUNT(*) FROM Loans WHERE Status = 'Borrowed') as ActiveLoans,
                            (SELECT COUNT(*) FROM Authors) as TotalAuthors";
            return await conn.QueryFirstAsync(sql);
        }
    }
}
