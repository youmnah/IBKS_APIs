using APIs_BAL;
using System.Data;
using APIs_DAL.Data;
using System.Reflection;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace APIs_DAL.Repository
{
    public class RepositoryProjects : IProjects
    {
        private readonly APIsDBContext _context;

        public RepositoryProjects(APIsDBContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Project>> GetProjects(int customer)
        {
            SqlParameter? CustomerID = new("CustomerID", customer);            
            return await _context.Projects.FromSqlRaw("EXEC dbo.Customer_ProjectsList  @CustomerID", CustomerID).ToListAsync();
        }

        public async Task<ProjectDetails> GetProject(int customer, int id)
        {
            ProjectDetails projectDetails = new();
            try
            {
                if (customer > 0 && id > 0)
                {
                    SqlParameter? ProjectID = new("ProjectID", id);
                    SqlParameter? CustomerID = new("CustomerID", customer);
                    Project project = (await _context.Projects.FromSqlRaw("EXEC dbo.Project_Get @CustomerID, @ProjectID", CustomerID, ProjectID).ToListAsync()).First();
                    if (project != null)
                    {
                        List<ExpensesList> Expenses = await _context.ExpensesList.FromSqlRaw("EXEC dbo.Project_ExpensesList @ProjectID", ProjectID).ToListAsync();
                        projectDetails = new()
                        {
                            Project = project,
                            ExpensesList = Expenses
                        };
                    }
                }
            }
            catch { projectDetails = new(); }
            return projectDetails;
        }

        public async Task<string> DeleteProject(int customer, int id)
        {
            string res = "";
            try
            {
                if (customer > 0 && id > 0)
                {
                    SqlParameter? ProjectID = new("ProjectID", id);
                    SqlParameter? CustomerID = new("CustomerID", customer);
                    res = (await _context.StringResponse.FromSqlRaw("EXEC dbo.Project_Delete  @ProjectID", ProjectID).ToListAsync()).First().Resp;
                }
            }
            catch { res = "ERROR"; }
            return res;
        }

        public async Task<IEnumerable<ExpensesTypeList>> GetExpensesTypeList()
        {
            return await _context.ExpensesTypeList.FromSqlRaw("EXEC dbo.Project_ExpensesTypeList").ToListAsync();
        }

        public async Task<IEnumerable<StatusList>> GetStatusList()
        {
            return await _context.StatusList.FromSqlRaw("EXEC dbo.Project_StatusList").ToListAsync();
        }

        public async Task<string> ProjectSave(int customer, PostProjectDetails ProjectDetails)
        {
            SqlParameter? CustomerID = new("CustomerID", customer);
            SqlParameter? ProjectID = new("ProjectID", ProjectDetails.Project.ProjectID);
            SqlParameter? ProjectName = new("ProjectName", ProjectDetails.Project.ProjectName);
            SqlParameter? Budget = new("Budget", ProjectDetails.Project.Budget);
            SqlParameter? StartDate = new("StartDate", ProjectDetails.Project.StartDate);
            StartDate.SqlDbType = SqlDbType.DateTime;
            SqlParameter? EndDate = new("EndDate", ProjectDetails.Project.EndDate);
            EndDate.SqlDbType = SqlDbType.DateTime;
            SqlParameter? StatusID = new("StatusID", ProjectDetails.Project.StatusID);
            DataTable table = ToDataTable(ProjectDetails.ExpensesList);
            SqlParameter? Expenses = new("@Expenses", SqlDbType.Structured)
            {
                Value = table,
                TypeName = "[dbo].[Project_Expenses_Type]"
            };
            return (await _context.StringResponse.FromSqlRaw("EXEC dbo.Project_Save @CustomerID, @ProjectID, @ProjectName, @Budget, " +
                "@StartDate, @EndDate, @StatusID, @Expenses",
                CustomerID, ProjectID, ProjectName, Budget, StartDate, EndDate, StatusID, Expenses).ToListAsync()).First().Resp;
        }

        static DataTable ToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new(typeof(T).Name);
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                dataTable.Columns.Add(prop.Name);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            return dataTable;
        }
    }
}