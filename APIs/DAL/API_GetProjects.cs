using APIs.Models;
using Microsoft.EntityFrameworkCore;

namespace APIs.DAL
{
    public class API_GetProjects : DbContext
    {
        public API_GetProjects() { }
        public API_GetProjects(DbContextOptions<API_GetProjects> options) : base(options){}

        public DbSet<Project> Projects { get; set; }
        public DbSet<ExpensesList> ExpensesList { get; set; }
    }
}