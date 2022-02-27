using APIs_BAL;
using Microsoft.EntityFrameworkCore;

namespace APIs_DAL.Data
{
    public class APIsDBContext : DbContext
    {
        public APIsDBContext() { }
        public APIsDBContext(DbContextOptions<APIsDBContext> options) : base(options) { }
        public DbSet<Customer> Customer { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ExpensesList> ExpensesList { get; set; }
        public DbSet<Project_Expenses_Type> ProjectExpensesType { get; set; }
        public DbSet<StatusList> StatusList { get; set; }
        public DbSet<ExpensesTypeList> ExpensesTypeList { get; set; }
        public DbSet<StringResponse> StringResponse { get; set; }
    }
}