using APIs.Models;
using Microsoft.EntityFrameworkCore;

namespace APIs.DAL
{
    public class API_Authentication : DbContext
    {
        public API_Authentication() { }
        public API_Authentication(DbContextOptions<API_Authentication> options) : base(options) { }

        public DbSet<Customer> Customer { get; set; }
    }
}