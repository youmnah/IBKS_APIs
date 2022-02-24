using Microsoft.EntityFrameworkCore;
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

    [Keyless]
    public class StringResponse
    {
        public string Resp { get; set; }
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
    public class StatusList
    {
        [Key]
        public int StatusID { get; set; }
        public string Status { get; set; }
    }
    public class ExpensesTypeList
    {
        [Key]
        public int ExpensesTypeID { get; set; }
        public string ExpensesType { get; set; }
    }

    [Keyless]
    public class Project_Expenses_Type
    {
        public int ExpensesID { get; set; }
        public DateTime ExpensesDateTime { get; set; }
        public int ExpensesTypeID { get; set; }
        public string Expenses { get; set; }
        public int Cost { get; set; }
    }

    public class PostProject
    {
        public int ProjectID { get; set; }
        public string ProjectName { get; set; }
        public int Budget { get; set; }
        public int StatusID { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class PostExpensesList
    {
        public int ExpensesID { get; set; }
        public int ExpensesTypeID { get; set; }
        public string Expenses { get; set; }
        public int Cost { get; set; }
    }

    public class PostProjectDetails
    {
        public PostProject Project { get; set; }
        public List<PostExpensesList> ExpensesList { get; set; }
    }
}