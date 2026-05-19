using Dapper;
using LibraryManagementSystem.Web.Models;
using LibraryManagementSystem.Web.Data;

namespace LibraryManagementSystem.Web.Repositories
{
    public interface IUserRepository
    {
        Task<User?> AuthenticateAsync(string email, string password);
        Task<int> RegisterAsync(User user);
        Task<User?> GetUserByEmailAsync(string email);
        Task<IEnumerable<User>> GetAllMembersAsync();
    }

    public class UserRepository : IUserRepository
    {
        private readonly DbConnector _db;

        public UserRepository(DbConnector db)
        {
            _db = db;
        }

        public async Task<User?> AuthenticateAsync(string email, string password)
        {
            using var conn = _db.CreateConnection();
            string sql = "SELECT * FROM Users WHERE Email = @Email AND Password = @Password";
            return await conn.QueryFirstOrDefaultAsync<User>(sql, new { Email = email, Password = password });
        }

        public async Task<int> RegisterAsync(User user)
        {
            using var conn = _db.CreateConnection();
            string sql = @"INSERT INTO Users (Name, Email, Password, Role) 
                           VALUES (@Name, @Email, @Password, 'Member');
                           SELECT CAST(SCOPE_IDENTITY() as int)";
            return await conn.ExecuteScalarAsync<int>(sql, user);
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            using var conn = _db.CreateConnection();
            string sql = "SELECT * FROM Users WHERE Email = @Email";
            return await conn.QueryFirstOrDefaultAsync<User>(sql, new { Email = email });
        }

        public async Task<IEnumerable<User>> GetAllMembersAsync()
        {
            using var conn = _db.CreateConnection();
            return await conn.QueryAsync<User>("SELECT * FROM Users WHERE Role = 'Member'");
        }
    }
}
