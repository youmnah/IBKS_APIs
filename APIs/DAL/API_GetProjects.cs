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
        public DbSet<StatusList> StatusList { get; set; }
        public DbSet<ExpensesTypeList> ExpensesTypeList { get; set; }
        public DbSet<StringResponse> StringResponse { get; set; }
        public DbSet<Project_Expenses_Type> Project_Expenses_Type { get; set; }
    }
}