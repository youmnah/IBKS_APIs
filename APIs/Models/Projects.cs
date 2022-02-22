using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APIs.Models
{
    public class Project
    {
        [Key]
        public int ProjectID { get; set; }
        public string ProjectName { get; set; }
        public int Budget { get; set; }
        public string Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class ProjectDetails
    {
        public Project Project { get; set; }
        public List<ExpensesList> ExpensesList { get; set; }
    }

    public class ExpensesList
    {
        [Key]
        public int ExpensesID { get; set; }
        public DateTime ExpensesDateTime { get; set; }
        public string ExpensesType { get; set; }
        public string Expenses { get; set; }
        public int Cost { get; set; }
    }
}